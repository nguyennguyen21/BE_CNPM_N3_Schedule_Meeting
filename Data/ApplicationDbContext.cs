using System;
using System.Collections.Generic;
using BE_Schedule.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace BE_Schedule.Data;

public partial class ApplicationDbContext : DbContext
{
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
   
    public virtual DbSet<User> Users { get; set; } = null;
    public virtual DbSet<Event> Events { get; set; } = null!;
    public virtual DbSet<Meeting> Meetings { get; set; } = null!;
  
}
