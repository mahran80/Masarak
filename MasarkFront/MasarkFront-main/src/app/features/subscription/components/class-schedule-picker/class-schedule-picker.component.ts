import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SectionOptionDto } from '../../../../core/models/subscription.model';

@Component({
  selector: 'app-class-schedule-picker',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './class-schedule-picker.component.html',
  styleUrls: ['./class-schedule-picker.component.css']
})
export class ClassSchedulePickerComponent {
  @Input() sections: SectionOptionDto[] = [];
  @Input() selectedClassId: number | null = null;
  @Input() loading = false;

  @Output() classSelected = new EventEmitter<number>();

  selectClass(classId: number, isFull: boolean): void {
    if (isFull) return;
    this.selectedClassId = classId;
    this.classSelected.emit(classId);
  }

  onKeyDown(event: KeyboardEvent, classId: number, isFull: boolean): void {
    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault();
      this.selectClass(classId, isFull);
    }
  }

  formatTime(isoString: string): string {
    if (!isoString) return '';
    try {
      const d = new Date(isoString);
      return d.toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' });
    } catch {
      return isoString;
    }
  }

  getDayNameAr(isoString: string): string {
    if (!isoString) return '';
    try {
      const d = new Date(isoString);
      return d.toLocaleDateString('ar-EG', { weekday: 'long' });
    } catch {
      return 'حصة مجدولة';
    }
  }
}
