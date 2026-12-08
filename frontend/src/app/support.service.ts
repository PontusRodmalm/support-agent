import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Ticket {
  id: number;
  title: string;
  description: string;
  status: string;
  priority: string;
  createdBy: string;
}

export interface ChatResponse {
  reply: string;
  role: string;
  toolsUsed: string[];
}

@Injectable({
  providedIn: 'root',
})
export class SupportService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5244/api';

  getTickets(): Observable<Ticket[]> {
    return this.http.get<Ticket[]>(`${this.apiUrl}/tickets`);
  }

  sendMessage(message: string, role: 'User' | 'Admin'): Observable<ChatResponse> {
    return this.http.post<ChatResponse>(`${this.apiUrl}/chat`, { message, role });
  }
}
