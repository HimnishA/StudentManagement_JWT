import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StudentService } from '../../services/student.service';

@Component({
  standalone: true,
  selector: 'app-students',
  imports: [CommonModule, FormsModule],
  template: `
    <h2>Students</h2>

    <input [(ngModel)]="student.name" placeholder="Name" />
    <input [(ngModel)]="student.class" placeholder="Class" />
    <input [(ngModel)]="student.section" placeholder="Section" />
    <button (click)="add()">Add</button>

    <ul>
      <li *ngFor="let s of students">
        {{s.name}} - {{s.class}} - {{s.section}}
        <button (click)="delete(s.id)">Delete</button>
      </li>
    </ul>
  `
})
export class StudentsComponent implements OnInit {
  students: any[] = [];
  student = { name: '', class: '', section: '' };

  constructor(
    private service: StudentService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.load();
  }

  load() {
    this.service.getStudents().subscribe(res => {
      this.students = res;
      this.cd.detectChanges(); //  KEY LINE
    });
  }

  add() {
    this.service.addStudent(this.student).subscribe(() => {
      this.student = { name: '', class: '', section: '' };
      this.load();
    });
  }

  delete(id: number) {
    this.service.deleteStudent(id).subscribe(() => this.load());
  }
}
