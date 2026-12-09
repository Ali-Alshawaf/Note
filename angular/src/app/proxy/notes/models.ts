import type { AuditedEntityDto } from '@abp/ng.core';

export interface NoteDto extends AuditedEntityDto<string> {
  title: string;
  content: string;
  isSent: boolean;
  sendMessageTime: string | null;
}

export interface CreateUpdateNoteDto {
  title: string;
  content: string;
  isSent: boolean;
  sendMessageTime: string | null;
}
