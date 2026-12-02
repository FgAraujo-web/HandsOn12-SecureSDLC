using HandsOn12.Api;
using Xunit;
public class RulesTests {
[Theory][InlineData(null)][InlineData("")][InlineData("  ")] public void RejectEmptyReason(string? reason)=>Assert.False(Rules.ValidReason(reason));
[Fact] public void RejectLongReason()=>Assert.False(Rules.ValidReason(new string('a',501)));
[Fact] public void AcceptReason()=>Assert.True(Rules.ValidReason("Acesso necessário"));
[Fact] public void DenyOtherOwner()=>Assert.False(Rules.CanRead("a","b",false));
[Fact] public void AllowOwner()=>Assert.True(Rules.CanRead("a","a",false));
[Fact] public void AllowApproverRead()=>Assert.True(Rules.CanRead("a","b",true));
[Fact] public void DenySelfApproval()=>Assert.False(Rules.CanDecide(new(){Owner="a"},"a","Approved"));
[Fact] public void DenySecondDecision()=>Assert.False(Rules.CanDecide(new(){Owner="a",Status="Approved"},"b","Rejected"));
[Fact] public void DenyInvalidState()=>Assert.False(Rules.CanDecide(new(){Owner="a"},"b","Pending"));
[Theory][InlineData("Approved")][InlineData("Rejected")] public void AllowDecision(string status)=>Assert.True(Rules.CanDecide(new(){Owner="a"},"b",status));
}
