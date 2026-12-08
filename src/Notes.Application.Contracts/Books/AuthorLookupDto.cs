using System;
using Volo.Abp.Application.Dtos;

namespace Notes.Books;

public class AuthorLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
