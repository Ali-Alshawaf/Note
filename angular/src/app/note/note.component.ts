import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import {
  ListService,
  LocalizationPipe,
  PagedResultDto,
  PermissionDirective,
} from '@abp/ng.core';
import {
  Confirmation,
  ConfirmationService,
  ModalCloseDirective,
  ModalComponent,
  NgxDatatableDefaultDirective,
  NgxDatatableListDirective,
  ButtonComponent,
} from '@abp/ng.theme.shared';
import { NoteDto, NoteService } from '../proxy/notes';

@Component({
  selector: 'app-note',
  templateUrl: './note.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NgxDatatableModule,
    ModalComponent,
    NgxDatatableListDirective,
    NgxDatatableDefaultDirective,
    PermissionDirective,
    ModalCloseDirective,
    LocalizationPipe,
    DatePipe,
    ButtonComponent,
  ],
  providers: [ListService],
})
export class NoteComponent {
  readonly list = inject(ListService);
  private readonly route = inject(ActivatedRoute);
  private readonly noteService = inject(NoteService);
  private readonly fb = inject(FormBuilder);
  private readonly confirmation = inject(ConfirmationService);

  notes = signal<PagedResultDto<NoteDto>>({ items: [], totalCount: 0 });
  selectedNote = signal<NoteDto | undefined>(undefined);
  form = signal(this.fb.group({
    title: ['', Validators.required],
    content: ['', Validators.required],
    isSent: [false as boolean],
    sendMessageTime: [''],
  }));
  isModalOpen = signal(false);

  constructor() {
    this.list.query$.subscribe(query => {
      this.noteService.getList(query).subscribe(result => this.notes.set(result));
    });

    if (this.route.snapshot.queryParamMap.get('create') === 'true') {
      this.createNote();
    }
  }

  createNote() {
    this.selectedNote.set(undefined);
    this.form.set(this.fb.group({
      title: ['', Validators.required],
      content: ['', Validators.required],
      isSent: [false as boolean],
      sendMessageTime: [''],
    }));
    this.isModalOpen.set(true);
  }

  editNote(id: string) {
    this.noteService.get(id).subscribe(note => {
      this.selectedNote.set(note);
      this.form.set(this.fb.group({
        title: [note.title, Validators.required],
        content: [note.content, Validators.required],
        isSent: [note.isSent as boolean],
        sendMessageTime: [note.sendMessageTime ? this.toInputDateTime(note.sendMessageTime) : ''],
      }));
      this.isModalOpen.set(true);
    });
  }

  delete(id: string) {
    this.confirmation.warn('::AreYouSureToDelete', '::AreYouSure').subscribe(status => {
      if (status === Confirmation.Status.confirm) {
        this.noteService.delete(id).subscribe(() => this.list.get());
      }
    });
  }

  save() {
    if (this.form().invalid) {
      return;
    }

    const value = this.form().getRawValue();
    const input = {
      title: value.title ?? '',
      content: value.content ?? '',
      isSent: value.isSent ?? false,
      sendMessageTime: value.sendMessageTime || null,
    };
    const selected = this.selectedNote();
    const request = selected?.id
      ? this.noteService.update(selected.id, input)
      : this.noteService.create(input);

    request.subscribe(() => {
      this.isModalOpen.set(false);
      this.list.get();
    });
  }

  private toInputDateTime(value: string): string {
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? '' : date.toISOString().slice(0, 16);
  }
}
