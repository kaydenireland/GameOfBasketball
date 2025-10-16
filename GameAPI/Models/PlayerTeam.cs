using System;
using System.Collections.Generic;

namespace GameAPI.Models;

public partial class PlayerTeam
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int TeamId { get; set; }

}
