import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { LocalizationPipe } from '@abp/ng.core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { NoteDto, NoteService } from '../proxy/notes';

@Component({
  selector: 'app-note-detail',
  templateUrl: './note-detail.component.html',
  styleUrls: ['./note-detail.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DatePipe, LocalizationPipe, RouterLink],
})
export class NoteDetailComponent {
  readonly note = signal<NoteDto | undefined>(undefined);
  private readonly route = inject(ActivatedRoute);
  private readonly noteService = inject(NoteService);

  constructor() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.noteService.get(id).subscribe(note => this.note.set(note));
    }
  }

  hasScheduledDate(note: NoteDto): boolean {
    if (!note.sendMessageTime) {
      return false;
    }

    const date = new Date(note.sendMessageTime);
    return !Number.isNaN(date.getTime()) && date.getFullYear() > 1900;
  }
}
