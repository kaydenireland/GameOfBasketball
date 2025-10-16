using System;
using System.Collections.Generic;

namespace GameAPI.Models;

public partial class Game
{
    public int Id { get; set; }

    public int HomeTeamId { get; set; }

    public int AwayTeamId { get; set; }

    public string? Location { get; set; }

    public DateTimeOffset GameDateTime { get; set; }

}
