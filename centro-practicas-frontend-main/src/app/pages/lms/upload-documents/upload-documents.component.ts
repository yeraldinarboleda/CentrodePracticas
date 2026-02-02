import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IndexedDbService } from '../../../shared/services/indexed-db.service';

@Component({
  selector: 'app-upload-documents',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './upload-documents.component.html',
  styleUrls: ['./upload-documents.component.scss']
})
export class UploadDocumentsComponent {
  selectedFile!: File;
  message = '';

  constructor(private dbService: IndexedDbService) {}

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  async upload() {
    if (!this.selectedFile) return;

    await this.dbService.addDocument(this.selectedFile);
    this.message = 'Documento guardado localmente ✔️';
  }
}
