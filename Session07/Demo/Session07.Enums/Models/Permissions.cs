namespace Session07.Enums.Models;

// [Flags]: each member is its own bit (a power of 2), so values can be combined.
[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,     // 0001
    Write = 2,    // 0010
    Delete = 4,   // 0100
    Admin = Read | Write | Delete   // 0111 = 7
}
