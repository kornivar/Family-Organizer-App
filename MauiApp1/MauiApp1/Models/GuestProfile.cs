using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.Models;

public sealed class GuestProfile
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public string AvatarSource { get; init; } = "avatar_default_256.png";
    public bool HasPassword { get; init; }
}

