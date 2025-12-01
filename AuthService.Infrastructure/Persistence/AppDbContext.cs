using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AuthService.Infrastructure.Persistence;

/// <summary>
/// Unified DbContext for PostgreSQL database - handles all database operations
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Entity sets
    public DbSet<UserAddress> UserAddresses => Set<UserAddress>();
    public DbSet<UserRefreshToken> RefreshTokens => Set<UserRefreshToken>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<RolePermissionMapping> RolePermissionMappings => Set<RolePermissionMapping>();
    public DbSet<PagePermissionMapping> PagePermissionMappings => Set<PagePermissionMapping>();
    public DbSet<PageFeatureMapping> PageFeatureMappings => Set<PageFeatureMapping>();
    public DbSet<RoleHierarchy> RoleHierarchies => Set<RoleHierarchy>();
    public DbSet<UserRoleMapping> UserRoleMappings => Set<UserRoleMapping>();
    public DbSet<RoleDepartmentMapping> RoleDepartmentMappings => Set<RoleDepartmentMapping>();

    // IAppDbContext properties for compatibility
    public new DbSet<IdentityUserRole<Guid>> UserRoles => Set<IdentityUserRole<Guid>>();
    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<ApplicationRole> ApplicationRoles => Set<ApplicationRole>();

    // Expose Database property for raw SQL operations
    public new DatabaseFacade Database => base.Database;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure Identity tables
        builder.Entity<ApplicationUser>(b =>
        {
            b.ToTable("ApplicationUsers");
        });

        builder.Entity<ApplicationRole>(b =>
        {
            b.ToTable("ApplicationRoles");
            b.HasOne(r => r.Department)
                .WithMany(d => d.Roles)
                .HasForeignKey(r => r.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(r => r.Name);
        });

        builder.Entity<IdentityUserRole<Guid>>(b =>
        {
            b.ToTable("UserRoles");
            b.HasIndex(ur => ur.UserId);
        });

        builder.Entity<IdentityUserLogin<Guid>>(b =>
        {
            b.ToTable("UserLogins");
        });

        builder.Entity<IdentityUserToken<Guid>>(b =>
        {
            b.ToTable("UserTokens");
        });

        builder.Entity<IdentityRoleClaim<Guid>>(b =>
        {
            b.ToTable("RoleClaims");
        });

        builder.Entity<IdentityUserClaim<Guid>>(b =>
        {
            b.ToTable("UserClaims");
        });

        // Configure UserAddress
        builder.Entity<UserAddress>(b =>
        {
            b.ToTable("UserAddresses");
            b.Property(e => e.Id).ValueGeneratedOnAdd();
            b.Property(e => e.CreatedAt).HasDefaultValueSql("timezone('utc', now())");
        });

        // Configure UserRefreshToken
        builder.Entity<UserRefreshToken>(b =>
        {
            b.ToTable("UserRefreshTokens");
        });

        // Configure Department
        builder.Entity<Department>(b =>
        {
            b.ToTable("Departments");
            b.Property(e => e.Name).IsRequired().HasMaxLength(100);
            b.Property(e => e.Description).HasMaxLength(500);
            b.HasIndex(e => e.Name).IsUnique();
        });

        // Configure Permission
        builder.Entity<Permission>(b =>
        {
            b.ToTable("Permissions");
        });

        // Configure Feature
        builder.Entity<Feature>(b =>
        {
            b.ToTable("Features");
            b.Property(e => e.Icon).HasMaxLength(100);
            b.HasOne(f => f.ParentFeature)
                .WithMany(f => f.SubFeatures)
                .HasForeignKey(f => f.ParentFeatureId);
            b.HasIndex(f => new { f.ParentFeatureId, f.IsActive });
            b.HasIndex(f => new { f.IsMainMenu, f.IsActive });
            b.HasIndex(f => f.DisplayOrder);
        });

        // Configure Page
        builder.Entity<Page>(b =>
        {
            b.ToTable("Pages");
            b.Property(e => e.Url).IsRequired().HasMaxLength(500);
            b.HasIndex(p => p.IsActive);
            b.HasIndex(p => p.DisplayOrder);
            b.HasIndex(p => p.MenuContext);
        });

        // Configure RolePermissionMapping
        builder.Entity<RolePermissionMapping>(b =>
        {
            b.ToTable("RolePermissionMappings");
            b.HasOne(rpm => rpm.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rpm => rpm.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(rpm => rpm.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rpm => rpm.PermissionId);
            b.HasIndex(rpm => new { rpm.RoleId, rpm.PermissionId }).IsUnique();
            b.HasIndex(rpm => new { rpm.RoleId, rpm.IsActive });
            b.HasIndex(rpm => new { rpm.PermissionId, rpm.IsActive });
        });

        // Configure PagePermissionMapping - FIXED: Added .WithMany()
        builder.Entity<PagePermissionMapping>(b =>
        {
            b.ToTable("PagePermissionMappings");
            b.HasOne(ppm => ppm.Page)
                .WithMany(p => p.PagePermissions)
                .HasForeignKey(ppm => ppm.PageId);
            b.HasOne(ppm => ppm.Permission)
                .WithMany(p => p.PagePermissions)  // FIXED: Added WithMany()
                .HasForeignKey(ppm => ppm.PermissionId);
            b.HasIndex(ppm => new { ppm.PageId, ppm.PermissionId }).IsUnique();
            b.HasIndex(ppm => ppm.IsActive);
            b.HasIndex(ppm => new { ppm.PermissionId, ppm.IsActive });
        });

        // Configure PageFeatureMapping
        builder.Entity<PageFeatureMapping>(b =>
        {
            b.ToTable("PageFeatureMappings");
            b.HasOne(pfm => pfm.Page)
                .WithMany(p => p.PageFeatures)
                .HasForeignKey(pfm => pfm.PageId);
            b.HasOne(pfm => pfm.Feature)
                .WithMany(f => f.PageFeatures)
                .HasForeignKey(pfm => pfm.FeatureId);
            b.HasIndex(pfm => new { pfm.PageId, pfm.FeatureId }).IsUnique();
            b.HasIndex(pfm => pfm.FeatureId);
        });

        // Configure RoleHierarchy - FIXED: Added .WithMany()
        builder.Entity<RoleHierarchy>(b =>
        {
            b.ToTable("RoleHierarchies");
            b.HasOne(rh => rh.ParentRole)
                .WithMany(r => r.ParentRoleHierarchies)  // FIXED: Added WithMany()
                .HasForeignKey(rh => rh.ParentRoleId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(rh => rh.ChildRole)
                .WithMany(r => r.ChildRoleHierarchies)  // FIXED: Added WithMany()
                .HasForeignKey(rh => rh.ChildRoleId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(rh => new { rh.ParentRoleId, rh.ChildRoleId }).IsUnique();
        });

        // Configure UserRoleMapping - FIXED: Added .WithMany()
        builder.Entity<UserRoleMapping>(b =>
        {
            b.ToTable("UserRoleMappings");
            b.Property(e => e.AssignedByEmail).IsRequired().HasMaxLength(256);
            b.HasOne(urm => urm.User)
                .WithMany(u => u.UserRoleMappings)  // FIXED: Added WithMany()
                .HasForeignKey(urm => urm.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(urm => urm.Role)
                .WithMany(r => r.UserRoleMappings)  // FIXED: Added WithMany()
                .HasForeignKey(urm => urm.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(urm => urm.Department)
                .WithMany(d => d.UserRoleMappings)  // FIXED: Added WithMany()
                .HasForeignKey(urm => urm.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(urm => new { urm.UserId, urm.RoleId, urm.DepartmentId });
            b.HasIndex(urm => new { urm.UserId, urm.IsActive });
        });

        // Configure RoleDepartmentMapping - FIXED: Added .WithMany()
        builder.Entity<RoleDepartmentMapping>(b =>
        {
            b.ToTable("RoleDepartmentMappings");
            b.HasOne(rdm => rdm.Role)
                .WithMany(r => r.RoleDepartmentMappings)  // FIXED: Added WithMany()
                .HasForeignKey(rdm => rdm.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(rdm => rdm.Department)
                .WithMany(d => d.RoleDepartmentMappings)  // FIXED: Added WithMany()
                .HasForeignKey(rdm => rdm.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(rdm => new { rdm.RoleId, rdm.DepartmentId }).IsUnique();
        });
    }
}
