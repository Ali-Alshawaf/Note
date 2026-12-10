import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { AuthService, LocalizationPipe } from '@abp/ng.core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { NoteDto, NoteService } from '../proxy/notes';

interface CalendarDay {
  date: Date;
  isCurrentMonth: boolean;
  isToday: boolean;
  notes: NoteDto[];
}

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [LocalizationPipe, RouterLink, DatePipe]
})
export class HomeComponent {
  private readonly authService = inject(AuthService);
  private readonly noteService = inject(NoteService);
  readonly notes = signal<NoteDto[]>([]);
  readonly currentMonth = signal(new Date(new Date().getFullYear(), new Date().getMonth(), 1));
  readonly calendarDays = computed(() => {
    const month = this.currentMonth();
    const firstDay = new Date(month.getFullYear(), month.getMonth(), 1);
    const firstCalendarDate = new Date(firstDay);
    firstCalendarDate.setDate(firstDay.getDate() - firstDay.getDay());
    const today = this.dateKey(new Date());

    return Array.from({ length: 42 }, (_, index): CalendarDay => {
      const date = new Date(firstCalendarDate);
      date.setDate(firstCalendarDate.getDate() + index);
      const dateKey = this.dateKey(date);

      return {
        date,
        isCurrentMonth: date.getMonth() === month.getMonth(),
        isToday: dateKey === today,
        notes: this.notes().filter(note => {
          const scheduledDate = this.getScheduledDate(note);
          return scheduledDate !== undefined && this.dateKey(scheduledDate) === dateKey;
        }),
      };
    });
  });

  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated;
  }

  get monthLabel(): string {
    return new Intl.DateTimeFormat(this.locale, { month: 'long', year: 'numeric' })
      .format(this.currentMonth());
  }

  get weekdays(): string[] {
    const formatter = new Intl.DateTimeFormat(this.locale, { weekday: 'short' });
    return Array.from({ length: 7 }, (_, index) => formatter.format(new Date(2024, 0, 7 + index)));
  }

  get locale(): string {
    return document.documentElement.lang || navigator.language || 'en';
  }

  login() {
    this.authService.navigateToLogin();
  }

  changeMonth(offset: number) {
    const month = this.currentMonth();
    this.currentMonth.set(new Date(month.getFullYear(), month.getMonth() + offset, 1));
  }

  private getScheduledDate(note: NoteDto): Date | undefined {
    if (!note.sendMessageTime) {
      return undefined;
    }

    const date = new Date(note.sendMessageTime);
    return !Number.isNaN(date.getTime()) && date.getFullYear() > 1900 ? date : undefined;
  }

  private dateKey(date: Date): string {
    return `${date.getFullYear()}-${date.getMonth()}-${date.getDate()}`;
  }

  constructor() {
    if (this.hasLoggedIn) {
      this.noteService.getList({ sorting: 'sendMessageTime', skipCount: 0, maxResultCount: 1000 })
        .subscribe(result => this.notes.set(result.items ?? []));
    }
  }
}
