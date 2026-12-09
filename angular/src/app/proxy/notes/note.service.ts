import { Injectable } from '@angular/core';
import { RestService } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import type { CreateUpdateNoteDto, NoteDto } from './models';

@Injectable({ providedIn: 'root' })
export class NoteService {
  apiName = 'Default';

  constructor(private restService: RestService) {}

  create = (input: CreateUpdateNoteDto) =>
    this.restService.request<any, NoteDto>(
      { method: 'POST', url: '/api/app/note', body: input },
      { apiName: this.apiName },
    );

  delete = (id: string) =>
    this.restService.request<any, void>(
      { method: 'DELETE', url: `/api/app/note/${id}` },
      { apiName: this.apiName },
    );

  get = (id: string) =>
    this.restService.request<any, NoteDto>(
      { method: 'GET', url: `/api/app/note/${id}` },
      { apiName: this.apiName },
    );

  getList = (input: PagedAndSortedResultRequestDto) =>
    this.restService.request<any, PagedResultDto<NoteDto>>(
      {
        method: 'GET',
        url: '/api/app/note',
        params: {
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );

  update = (id: string, input: CreateUpdateNoteDto) =>
    this.restService.request<any, NoteDto>(
      { method: 'PUT', url: `/api/app/note/${id}`, body: input },
      { apiName: this.apiName },
    );
}
