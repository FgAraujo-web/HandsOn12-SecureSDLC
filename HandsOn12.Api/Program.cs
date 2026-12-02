using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HandsOn12.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
var builder=WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx,log)=>log.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());
builder.Services.AddDbContext<AppDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
var key=builder.Configuration["Jwt:Key"];
if(string.IsNullOrWhiteSpace(key)||Encoding.UTF8.GetByteCount(key)<32) throw new InvalidOperationException("Configure Jwt:Key com pelo menos 32 bytes aleatórios.");
var signing=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{o.MapInboundClaims=false;o.TokenValidationParameters=new(){ValidateIssuer=true,ValidIssuer="SecureRequest",ValidateAudience=true,ValidAudience="SecureRequest.Api",ValidateLifetime=true,ValidateIssuerSigningKey=true,IssuerSigningKey=signing,NameClaimType="sub",RoleClaimType="role",ClockSkew=TimeSpan.Zero};});
builder.Services.AddAuthorization(); builder.Services.AddProblemDetails();
var app=builder.Build(); app.UseExceptionHandler(); app.UseHttpsRedirection(); app.UseSerilogRequestLogging(); app.UseAuthentication(); app.UseAuthorization();
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<AppDb>();db.Database.EnsureCreated();if(!db.Resources.Any()){db.Resources.Add(new Resource{Name="Portal interno"});db.SaveChanges();}}
string Actor(ClaimsPrincipal u)=>u.FindFirstValue("sub")!;
app.MapGet("/api/health",()=>Results.Ok(new{status="OK"}));
// Emissão de tokens exclusivamente para o laboratório local.
if(app.Environment.IsDevelopment()&&builder.Configuration.GetValue<bool>("Lab:EnableLogin")) app.MapPost("/api/lab/login",(Login input)=>{var roles = new Dictionary<string, string>
{
    {"colaborador", "Employee"},
    {"colaborador2", "Employee"},
    {"aprovador", "Approver"},
    {"admin", "Admin"}
};if(input.User is null||input.Password is null||!roles.TryGetValue(input.User,out var role))return Results.Unauthorized();var expected=builder.Configuration[$"Lab:Passwords:{input.User}"];if(string.IsNullOrEmpty(expected)||!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected),Encoding.UTF8.GetBytes(input.Password)))return Results.Unauthorized();var token=new JwtSecurityToken("SecureRequest","SecureRequest.Api",new[]{new Claim("sub",input.User),new Claim("role",role)},expires:DateTime.UtcNow.AddMinutes(15),signingCredentials:new SigningCredentials(signing,SecurityAlgorithms.HmacSha256));return Results.Ok(new{token=new JwtSecurityTokenHandler().WriteToken(token)});});
app.MapGet("/api/resources",async(AppDb db)=>await db.Resources.AsNoTracking().ToListAsync()).RequireAuthorization();
app.MapPost("/api/resources",async(CreateResource input,AppDb db,ClaimsPrincipal u)=>{if(string.IsNullOrWhiteSpace(input.Name)||input.Name.Length>100)return Results.BadRequest();var r=new Resource{Name=input.Name.Trim()};await using var tx=await db.Database.BeginTransactionAsync();db.Resources.Add(r);await db.SaveChangesAsync();db.Audit.Add(new(){Actor=Actor(u),Action="ResourceCreated",TargetId=r.Id});await db.SaveChangesAsync();await tx.CommitAsync();return Results.Created($"/api/resources/{r.Id}",r);}).RequireAuthorization(p=>p.RequireRole("Admin"));
app.MapPost("/api/requests",async(CreateRequest input,AppDb db,ClaimsPrincipal u)=>{if(!Rules.ValidReason(input.Reason)||!await db.Resources.AnyAsync(x=>x.Id==input.ResourceId))return Results.BadRequest();var r=new AccessRequest{Owner=Actor(u),ResourceId=input.ResourceId,Reason=input.Reason!.Trim()};await using var tx=await db.Database.BeginTransactionAsync();db.Requests.Add(r);await db.SaveChangesAsync();db.Audit.Add(new(){Actor=Actor(u),Action="RequestCreated",TargetId=r.Id});await db.SaveChangesAsync();await tx.CommitAsync();return Results.Created($"/api/requests/{r.Id}",r);}).RequireAuthorization(p=>p.RequireRole("Employee","Approver"));
app.MapGet("/api/requests",async(AppDb db,ClaimsPrincipal u)=>{var actor=Actor(u);var q=db.Requests.AsNoTracking();if(!u.IsInRole("Approver"))q=q.Where(x=>x.Owner==actor);return await q.ToListAsync();}).RequireAuthorization(p=>p.RequireRole("Employee","Approver"));
app.MapGet("/api/requests/{id:int}",async(int id,AppDb db,ClaimsPrincipal u)=>{var r=await db.Requests.FindAsync(id);return r is null||!Rules.CanRead(r.Owner,Actor(u),u.IsInRole("Approver"))?Results.NotFound():Results.Ok(r);}).RequireAuthorization(p=>p.RequireRole("Employee","Approver"));
app.MapPost("/api/requests/{id:int}/decision",async(int id,Decision input,AppDb db,ClaimsPrincipal u)=>{var r=await db.Requests.FindAsync(id);if(r is null)return Results.NotFound();if(r.Owner==Actor(u))return Results.Forbid();if(!Rules.CanDecide(r,Actor(u),input.Status))return Results.Conflict();r.Status=input.Status!;r.Version++;db.Audit.Add(new(){Actor=Actor(u),Action=r.Status,TargetId=id});try{await db.SaveChangesAsync();}catch(DbUpdateConcurrencyException){return Results.Conflict();}return Results.Ok(r);}).RequireAuthorization(p=>p.RequireRole("Approver"));
app.MapGet("/api/audit",async(AppDb db)=>await db.Audit.AsNoTracking().OrderByDescending(x=>x.Id).Take(100).ToListAsync()).RequireAuthorization(p=>p.RequireRole("Admin"));
app.Run();
public partial class Program { }
