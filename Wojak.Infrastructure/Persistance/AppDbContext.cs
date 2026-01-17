using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Persistance;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User>(options)
{
    public DbSet<Message> Messages { get; set; }
    public DbSet<FriendRequest> FriendRequests { get; set; }
    public DbSet<UserFriend> UserFriends { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Connections> Connections { get; set; }
    public DbSet<Maps> Maps { get; set; }
    public DbSet<Pins> Pins { get; set; }
    public DbSet<MessageRecipient> MessageRecipients { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Conversation>()
            .HasMany(c => c.Users)
            .WithMany(u => u.Conversations);

        builder.Entity<Message>()
            .HasOne(m => m.Conversation)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MessageRecipient>()
            .Property(x => x.EncryptedMessage).HasColumnName("EncryptedMessage");
        builder.Entity<Message>()
            .HasMany(x => x.MessageRecipients)
            .WithOne(x => x.Message);

        builder.Entity<Message>()
            .HasOne(x => x.Sender)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.SenderId);

        builder.Entity<UserFriend>()
            .HasKey(uf => new { uf.UserId, uf.FriendId });

        builder.Entity<FriendRequest>()
            .HasKey(x => new { x.SenderId, x.ReceiverId });

        builder.Entity<FriendRequest>()
        .HasOne(fr => fr.Sender)
        .WithMany()
        .HasForeignKey(fr => fr.SenderId)
        .OnDelete(DeleteBehavior.Restrict); // or NoAction in latest EF Core

        builder.Entity<FriendRequest>()
            .HasOne(fr => fr.Receiver)
            .WithMany()
            .HasForeignKey(fr => fr.ReceiverId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserFriend>()
            .HasKey(x => new { x.FriendId, x.UserId });

        builder.Entity<UserFriend>()
        .HasOne(uf => uf.User)
        .WithMany(u => u.Friends)  // Ensure correct relationship
        .HasForeignKey(uf => uf.UserId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<UserFriend>()
            .HasOne(uf => uf.Friend)
            .WithMany() // Important: No navigation property here to avoid the conflict
            .HasForeignKey(uf => uf.FriendId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
