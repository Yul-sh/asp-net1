using System;
using System.Collections.Generic;

namespace WebApplication9.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public string? Category { get; set; }

    public int Stock { get; set; }

    public DateTime CreatedDate { get; set; }
}
