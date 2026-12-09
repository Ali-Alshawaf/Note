using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace Notes;

public class NotesDataSeederContributor
    : IDataSeedContributor, ITransientDependency
{


    public NotesDataSeederContributor(
        )
    {
        
    }

    public async Task SeedAsync(DataSeedContext context)
    {
     
        
    }



    }

    
