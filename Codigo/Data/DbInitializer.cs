using Microsoft.EntityFrameworkCore;

namespace Servir.Data
{
    public class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Certifica-se de que o banco de dados existe e aplica as migrações pendentes
                context.Database.Migrate();

                // Aqui você pode adicionar dados iniciais se desejar
                // Por exemplo, adicionar um usuário administrador padrão

                context.SaveChanges();
            }
        }
    }
}
