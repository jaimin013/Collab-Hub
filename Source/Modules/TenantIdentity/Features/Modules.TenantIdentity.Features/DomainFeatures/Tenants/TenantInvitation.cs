using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Features.Domain;
using Shared.Kernel.DomainKernel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Modules.TenantIdentity.Features.DomainFeatures.Tenants
{
    public class TenantInvitation : ValueObject
    {
        public Guid UserId { get; set; }
        public TenantRole Role { get; set; }
        public string Email { get; set; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return UserId;
            yield return Role;
        }
    }

    public class TenantInvitationEFConfiguration : IEntityTypeConfiguration<TenantInvitation>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TenantInvitation> builder)
        {
            builder.HasNoKey();
            builder.ToTable("TenantInvitations");
        }
    }
}
