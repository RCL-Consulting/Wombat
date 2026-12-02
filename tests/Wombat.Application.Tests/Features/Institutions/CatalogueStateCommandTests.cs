using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Colleges;
using Wombat.Application.Features.Institutions.Commands.ReactivateSpeciality;
using Wombat.Application.Features.Institutions.Commands.ReactivateSubSpeciality;
using Wombat.Application.Features.Institutions.Commands.UpdateSpeciality;
using Wombat.Application.Features.Institutions.Commands.UpdateSubSpeciality;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Institutions;

/// <summary>
/// T401: a College's, a speciality's and a sub-speciality's state is its own commands', as an institution's is (T302, flow
/// 18's Q5). Reactivate makes an inactive record active again, for whoever may deactivate it; a save keeps the state it
/// found, so no save deactivates or reactivates.
/// </summary>
public sealed class CatalogueStateCommandTests : IAsyncLifetime
{
    private ApplicationDbContext _db = null!;
    private int _cpsaId;
    private int _cnsaId;
    private int _paediatricsId;
    private int _neonatologyId;

    public async Task InitializeAsync()
    {
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        var cpsa = new College { Name = "College of Paediatricians of South Africa", ShortCode = "CPSA", IsActive = false };
        var cnsa = new College { Name = "College of Neurologists of South Africa", ShortCode = "CNSA" };
        _db.Colleges.AddRange(cpsa, cnsa);
        await _db.SaveChangesAsync();
        var paediatrics = new Speciality { CollegeId = cpsa.Id, Name = "Paediatrics", IsActive = false };
        _db.Set<Speciality>().Add(paediatrics);
        await _db.SaveChangesAsync();
        var neonatology = new SubSpeciality { SpecialityId = paediatrics.Id, Name = "Neonatology", IsActive = false };
        _db.Set<SubSpeciality>().Add(neonatology);
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();

        (_cpsaId, _cnsaId, _paediatricsId, _neonatologyId) = (cpsa.Id, cnsa.Id, paediatrics.Id, neonatology.Id);
    }

    public async Task DisposeAsync() => await _db.DisposeAsync();

    [Fact]
    public async Task ReactivateCollege_IsTheAdministrators_AndMakesItActive()
    {
        var byCollegeAdmin = () => new ReactivateCollegeCommandHandler(_db).Handle(
            new ReactivateCollegeCommand(_cpsaId, TestPrincipals.CollegeAdmin(_cpsaId)), CancellationToken.None);
        await byCollegeAdmin.Should().ThrowAsync<UnauthorizedAccessException>();
        (await IsActive<College>(_cpsaId)).Should().BeFalse();

        await new ReactivateCollegeCommandHandler(_db).Handle(
            new ReactivateCollegeCommand(_cpsaId, TestPrincipals.Administrator()), CancellationToken.None);

        (await IsActive<College>(_cpsaId)).Should().BeTrue();
    }

    [Fact]
    public async Task ReactivateSpeciality_IsItsCollegesAdmins_AndMakesItActive()
    {
        var byAnotherCollege = () => new ReactivateSpecialityCommandHandler(_db).Handle(
            new ReactivateSpecialityCommand(_paediatricsId, TestPrincipals.CollegeAdmin(_cnsaId)), CancellationToken.None);
        await byAnotherCollege.Should().ThrowAsync<UnauthorizedAccessException>();
        (await IsActive<Speciality>(_paediatricsId)).Should().BeFalse();

        await new ReactivateSpecialityCommandHandler(_db).Handle(
            new ReactivateSpecialityCommand(_paediatricsId, TestPrincipals.CollegeAdmin(_cpsaId)), CancellationToken.None);

        (await IsActive<Speciality>(_paediatricsId)).Should().BeTrue();
    }

    [Fact]
    public async Task ReactivateSubSpeciality_IsItsCollegesAdmins_AndMakesItActive()
    {
        var byAnotherCollege = () => new ReactivateSubSpecialityCommandHandler(_db).Handle(
            new ReactivateSubSpecialityCommand(_neonatologyId, TestPrincipals.CollegeAdmin(_cnsaId)), CancellationToken.None);
        await byAnotherCollege.Should().ThrowAsync<UnauthorizedAccessException>();
        (await IsActive<SubSpeciality>(_neonatologyId)).Should().BeFalse();

        await new ReactivateSubSpecialityCommandHandler(_db).Handle(
            new ReactivateSubSpecialityCommand(_neonatologyId, TestPrincipals.Administrator()), CancellationToken.None);

        (await IsActive<SubSpeciality>(_neonatologyId)).Should().BeTrue();
    }

    [Fact]
    public async Task ASave_KeepsTheStateItFound()
    {
        var college = await new UpdateCollegeCommandHandler(_db).Handle(
            new UpdateCollegeCommand(_cpsaId, "College of Paediatricians of South Africa", "CPSA", "Edited.", TestPrincipals.Administrator()),
            CancellationToken.None);
        var speciality = await new UpdateSpecialityCommandHandler(_db).Handle(
            new UpdateSpecialityCommand(_paediatricsId, _cpsaId, "Paediatrics", "Edited.", TestPrincipals.Administrator()),
            CancellationToken.None);
        var sub = await new UpdateSubSpecialityCommandHandler(_db).Handle(
            new UpdateSubSpecialityCommand(_neonatologyId, _paediatricsId, "Neonatology", "Edited.", null, TestPrincipals.Administrator()),
            CancellationToken.None);

        (college.IsActive, speciality.IsActive, sub.IsActive).Should().Be((false, false, false));
        (await IsActive<College>(_cpsaId)).Should().BeFalse();
    }

    private async Task<bool> IsActive<T>(int id) where T : class
    {
        _db.ChangeTracker.Clear();
        var entity = await _db.Set<T>().FindAsync(id);
        return (bool)typeof(T).GetProperty("IsActive")!.GetValue(entity)!;
    }
}
