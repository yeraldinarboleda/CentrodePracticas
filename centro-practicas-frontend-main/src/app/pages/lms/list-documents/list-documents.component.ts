import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IndexedDbService } from '../../../shared/services/indexed-db.service';

@Component({
  selector: 'app-list-documents',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './list-documents.component.html',
  styleUrls: ['./list-documents.component.scss']
})
export class ListDocumentsComponent {
  documents: any[] = [];

  constructor(private dbService: IndexedDbService) {}

  async loadDocuments() {
    this.documents = await this.dbService.getDocuments();
  }

  download(doc: any) {
    const url = URL.createObjectURL(doc.file);
    const a = document.createElement('a');
    a.href = url;
    a.download = doc.name;
    a.click();
    URL.revokeObjectURL(url);
  }
}
