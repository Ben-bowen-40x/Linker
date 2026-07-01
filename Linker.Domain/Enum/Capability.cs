namespace Linker.Domain.Enum;

public enum Capability
{
    // ---- level-scoped (read Scope + assignments) ----
    LinkAdd = 1,
    LinkRenew = 2,
    LinkVerify = 3,
    ContactManage = 4,
    ReportViewSelf = 10,
    ReportViewBranch = 11,
    ReportExpiringLinks = 12,
    GoalViewBranch = 20,
    GoalEditBranch = 21,

    // ---- admin-set-scoped (read Administration, ignore Scope) ----
    PermissionGrant = 50,
    GoalViewEmployee = 51,
    GoalEditEmployee = 52,
}
