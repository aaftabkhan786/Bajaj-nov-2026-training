using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;

var factory = new InsuranceDbContextFactory();

try
{
    await using var context = factory.CreateDbContext(args);
    await context.Database.EnsureCreatedAsync();

    Console.WriteLine("Insurance Database is ready.");

    if (!await context.Customers.AnyAsync())
    {
        var customer = new Customer(
            "Rahul", "Sharma", "rahul.sharma@example.com",
            "9876543210", new DateTime(1990, 5, 15), "Pune, Maharashtra");

        var agent = new Agent(
            "Anita", "Desai", "anita.desai@example.com",
            "9123456780", "LIC-2026-001", new DateTime(2020, 1, 10));

        var insuranceType = new InsuranceType(
            "Health Insurance", "Comprehensive health coverage",
            5000m, 10_000_000m);

        context.Customers.Add(customer);
        context.Agents.Add(agent);
        context.InsuranceTypes.Add(insuranceType);
        await context.SaveChangesAsync();

        var policy = new InsurancePolicy(
            customer.Id, agent.Id, insuranceType.Id,
            "POL-2026-001", DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1), 12000m, 500000m);

        context.InsurancePolicies.Add(policy);
        await context.SaveChangesAsync();

        var beneficiary = new Beneficiary(
            policy.Id, "Neha Sharma", "Spouse",
            new DateTime(1992, 8, 20), "9988776655", 100m);

        var payment = new PremiumPayment(
            policy.Id, 12000m, "UPI", "TXN-2026-001");

        var claim = new Claim(
            policy.Id, "CLM-2026-001",
            "Hospitalization expenses", 45000m);

        context.Beneficiaries.Add(beneficiary);
        context.PremiumPayments.Add(payment);
        context.Claims.Add(claim);
        await context.SaveChangesAsync();

        var document = new ClaimDocument(
            claim.Id, "Hospital Bill", "/documents/hospital-bill.pdf", "Invoice");

        context.ClaimDocuments.Add(document);
        await context.SaveChangesAsync();

        Console.WriteLine("Sample insurance data added successfully.");
    }
    else
    {
        Console.WriteLine("The database already contains data; sample seeding was skipped.");
    }

    Console.WriteLine("\nDatabase summary:");
    Console.WriteLine($"Customers: {await context.Customers.CountAsync()}");
    Console.WriteLine($"Agents: {await context.Agents.CountAsync()}");
    Console.WriteLine($"Insurance types: {await context.InsuranceTypes.CountAsync()}");
    Console.WriteLine($"Policies: {await context.InsurancePolicies.CountAsync()}");
    Console.WriteLine($"Beneficiaries: {await context.Beneficiaries.CountAsync()}");
    Console.WriteLine($"Premium payments: {await context.PremiumPayments.CountAsync()}");
    Console.WriteLine($"Claims: {await context.Claims.CountAsync()}");
    Console.WriteLine($"Claim documents: {await context.ClaimDocuments.CountAsync()}");
}
catch (Exception exception)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Database operation failed: {exception.Message}");
    Console.ResetColor();
}
