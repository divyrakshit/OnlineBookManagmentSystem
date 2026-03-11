import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';

export interface CartItem {
  id: number;
  bookId: number;
  title: string;
  author: string;
  price: number;
  imageUrl: string;
  quantity: number;
}

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5112/api/cart';
  
  private cartCountSubject = new BehaviorSubject<number>(0);
  public cartCount$ = this.cartCountSubject.asObservable();

  getCart(): Observable<CartItem[]> {
    return this.http.get<CartItem[]>(this.apiUrl).pipe(
      tap(items => {
        const count = items.reduce((acc, item) => acc + item.quantity, 0);
        this.cartCountSubject.next(count);
      })
    );
  }

  addToCart(bookId: number, quantity: number = 1): Observable<any> {
    return this.http.post(this.apiUrl, { bookId, quantity });
  }

  removeFromCart(cartItemId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${cartItemId}`);
  }

  updateCartCount(count: number) {
    this.cartCountSubject.next(count);
  }
}
