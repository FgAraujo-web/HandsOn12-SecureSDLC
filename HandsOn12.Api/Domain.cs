using Microsoft.EntityFrameworkCore;
namespace HandsOn12.Api;
public class Resource { public int Id {get;set;} public string Name {get;set;} = ""; }
public class AccessRequest { public int Id {get;set;} public string Owner {get;set;} = ""; public int ResourceId {get;set;} public string Reason {get;set;} = ""; public string Status {get;set;} = "Pending"; public int Version {get;set;} }
public class AuditEntry { public int Id {get;set;} public string Actor {get;set;} = ""; public string Action {get;set;} = ""; public int TargetId {get;set;} public DateTimeOffset At {get;set;} = DateTimeOffset.UtcNow; }
public class AppDb(DbContextOptions<AppDb> options):DbContext(options) { public DbSet<Resource> Resources => Set<Resource>(); public DbSet<AccessRequest> Requests => Set<AccessRequest>(); public DbSet<AuditEntry> Audit => Set<AuditEntry>(); protected override void OnModelCreating(ModelBuilder b) { b.Entity<AccessRequest>().Property(x=>x.Version).IsConcurrencyToken(); b.Entity<AccessRequest>().HasOne<Resource>().WithMany().HasForeignKey(x=>x.ResourceId); } }
public record CreateRequest(int ResourceId,string? Reason);
public record Decision(string? Status);
public record CreateResource(string? Name);
public record Login(string? User,string? Password);
public static class Rules { public static bool ValidReason(string? s)=>!string.IsNullOrWhiteSpace(s)&&s.Length<=500; public static bool CanRead(string owner,string actor,bool privileged)=>owner==actor||privileged; public static bool CanDecide(AccessRequest r,string actor,string? status)=>r.Owner!=actor&&r.Status=="Pending"&&status is "Approved" or "Rejected"; }
