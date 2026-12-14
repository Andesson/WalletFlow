using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Seed;

public static class CategorySeed
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken ct = default)
    {
        var categories = new (string Code, string Name, string? ParentCode)[]
        {
            ("food", "Alimentação", null),
            ("food-restaurants", "Restaurantes", "food"),
            ("food-delivery", "Delivery", "food"),
            ("food-grocery", "Supermercado", "food"),
            ("food-bakery", "Padaria", "food"),
            ("food-snacks", "Lanches", "food"),
            ("food-cafes", "Cafés", "food"),
            ("transport", "Transporte", null),
            ("transport-fuel", "Combustível", "transport"),
            ("transport-rides", "Aplicativos de transporte", "transport"),
            ("transport-public", "Transporte público", "transport"),
            ("transport-parking", "Estacionamento", "transport"),
            ("transport-tolls", "Pedágios", "transport"),
            ("transport-maintenance", "Manutenção", "transport"),
            ("housing", "Moradia", null),
            ("housing-rent", "Aluguel", "housing"),
            ("housing-condo", "Condomínio", "housing"),
            ("housing-electricity", "Energia", "housing"),
            ("housing-water", "Água", "housing"),
            ("housing-internet", "Internet", "housing"),
            ("housing-maintenance", "Manutenção residencial", "housing"),
            ("health", "Saúde", null),
            ("health-consultations", "Consultas", "health"),
            ("health-exams", "Exames", "health"),
            ("health-medicine", "Medicamentos", "health"),
            ("health-insurance", "Plano de saúde", "health"),
            ("health-dental", "Odontologia", "health"),
            ("entertainment", "Lazer e entretenimento", null),
            ("entertainment-travel", "Viagens", "entertainment"),
            ("entertainment-tours", "Passeios", "entertainment"),
            ("entertainment-games", "Jogos", "entertainment"),
            ("entertainment-cinema", "Cinema", "entertainment"),
            ("entertainment-events", "Eventos", "entertainment"),
            ("entertainment-subscriptions", "Assinaturas de entretenimento", "entertainment"),
            ("education", "Educação", null),
            ("clothing", "Vestuário", null),
            ("personal-shopping", "Compras pessoais", null),
            ("services", "Serviços", null),
            ("pets", "Pets", null),
            ("taxes", "Impostos e taxas", null),
            ("investments", "Investimentos", null),
            ("transfers", "Transferências", null),
            ("other", "Outros", null)
        };

        foreach (var seed in categories)
        {
            var existing = await context.Categories.FirstOrDefaultAsync(category => category.Code == seed.Code, ct);
            if (existing is not null)
                continue;

            Guid? parentId = null;
            if (seed.ParentCode is not null)
            {
                var parent = await context.Categories.FirstOrDefaultAsync(category => category.Code == seed.ParentCode, ct);
                if (parent is null)
                    continue;
                parentId = parent.Id;
            }

            context.Categories.Add(Category.CreateSystem(seed.Code, seed.Name, TransactionType.Expense, parentId));
        }

        await context.SaveChangesAsync(ct);
    }
}
