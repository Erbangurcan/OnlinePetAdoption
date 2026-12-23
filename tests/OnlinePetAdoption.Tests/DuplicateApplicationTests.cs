using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

// K-07 CR-01, agreed on 22 December 2026: the same applicant cannot have more
// than one active (Submitted) application for the same animal (SR-04, T7).
// Applying again after a rejection is a team assumption. CR-04, agreed on
// 23 December 2026: IDs that differ only in letter case are the same applicant.
public class DuplicateApplicationTests
{
    private static readonly AdoptionAnimal Milo = new(Id: 1, IsAvailable: true);
    private static readonly AdoptionAnimal Hazel = new(Id: 3, IsAvailable: true);
    private static readonly Reviewer Staff = new("staff001", IsStaff: true);

    private readonly AdoptionApplicationService service = new();

    [Fact]
    public void Submit_SameApplicantWithSubmittedApplication_IsRefusedWithoutSaving()
    {
        var first = service.Submit(Milo, "applicant-001");

        Assert.ThrowsAny<InvalidOperationException>(() => service.Submit(Milo, "applicant-001"));

        var stored = Assert.Single(service.GetForAnimal(Milo.Id));
        Assert.Equal(first.Id, stored.Id);
        Assert.Equal(ApplicationStatus.Submitted, stored.Status);
    }

    [Fact]
    public void Submit_SameApplicantAfterRejection_IsAccepted()
    {
        var rejected = service.Submit(Milo, "applicant-001");
        service.Reject(rejected.Id, Staff);

        var again = service.Submit(Milo, "applicant-001");

        Assert.Equal(ApplicationStatus.Submitted, again.Status);
        Assert.Equal(2, service.GetForAnimal(Milo.Id).Count);
    }

    [Fact]
    public void Submit_SameApplicantForAnotherAnimal_IsAccepted()
    {
        service.Submit(Milo, "applicant-001");

        service.Submit(Hazel, "applicant-001");

        Assert.Single(service.GetForAnimal(Milo.Id));
        Assert.Single(service.GetForAnimal(Hazel.Id));
    }

    [Theory]
    [InlineData("A101", "a101")]
    [InlineData("applicant-001", "APPLICANT-001")]
    public void Submit_ApplicantIdDifferingOnlyInCase_IsRefusedWithoutSaving(string first, string second)
    {
        service.Submit(Milo, first);

        Assert.ThrowsAny<InvalidOperationException>(() => service.Submit(Milo, second));

        var stored = Assert.Single(service.GetForAnimal(Milo.Id));
        Assert.Equal(first, stored.ApplicantId);
    }

    [Fact]
    public async Task ConcurrentDuplicateSubmissions_StoreExactlyOneApplication()
    {
        for (var run = 0; run < 100; run++)
        {
            var store = new AdoptionApplicationService();
            using var start = new Barrier(2);

            var attempts = Enumerable.Range(0, 2)
                .Select(_ => Task.Run(() =>
                {
                    start.SignalAndWait();
                    try
                    {
                        store.Submit(Milo, "applicant-001");
                        return true;
                    }
                    catch (InvalidOperationException)
                    {
                        return false;
                    }
                }))
                .ToArray();
            var results = await Task.WhenAll(attempts);

            Assert.Equal(1, results.Count(accepted => accepted));
            Assert.Single(store.GetForAnimal(Milo.Id));
        }
    }
}
