import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class IndexedDbService {
  private dbName = 'LMS_DB';
  private storeName = 'documents';
  private db!: IDBDatabase;

  constructor() {
    this.initDB();
  }

  initDB() {
    const request = indexedDB.open(this.dbName, 1);

    request.onupgradeneeded = (event: any) => {
      this.db = event.target.result;
      if (!this.db.objectStoreNames.contains(this.storeName)) {
        this.db.createObjectStore(this.storeName, {
          keyPath: 'id',
          autoIncrement: true
        });
      }
    };

    request.onsuccess = (event: any) => {
      this.db = event.target.result;
    };
  }

  addDocument(file: File): Promise<void> {
    return new Promise((resolve, reject) => {
      const transaction = this.db.transaction([this.storeName], 'readwrite');
      const store = transaction.objectStore(this.storeName);

      const document = {
        name: file.name,
        type: file.type,
        file: file,
        date: new Date()
      };

      const request = store.add(document);

      request.onsuccess = () => resolve();
      request.onerror = () => reject();
    });
  }

  getDocuments(): Promise<any[]> {
    return new Promise((resolve) => {
      const transaction = this.db.transaction([this.storeName], 'readonly');
      const store = transaction.objectStore(this.storeName);
      const request = store.getAll();

      request.onsuccess = () => resolve(request.result);
    });
  }
}
