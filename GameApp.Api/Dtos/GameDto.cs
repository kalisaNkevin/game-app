namespace GameApp.Api.Dtos;
 
  public record GameDto
  {
      public int Id { get; set; }
      public string Name { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public string Genre { get; set; } = string.Empty;
      public DateTime ReleaseDate { get; set; }
      public decimal Price { get; set; }
  }
  public record GameForCreationDto
  {
      public string Name { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public string Genre { get; set; } = string.Empty;
      public DateTime ReleaseDate { get; set; }
      public decimal Price { get; set; }
  }
  public record GameForUpdateDto
  {
      public string Name { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public string Genre { get; set; } = string.Empty;
      public DateTime ReleaseDate { get; set; }
      public decimal Price { get; set; }
  }
  public record GameForPatchDto
  {
      public string? Name { get; set; }
      public string? Description { get; set; }
      public string? Genre { get; set; }
      public DateTime? ReleaseDate { get; set; }
      public decimal? Price { get; set; }
  }