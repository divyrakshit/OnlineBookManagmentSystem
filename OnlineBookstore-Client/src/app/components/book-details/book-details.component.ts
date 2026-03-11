import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink, Router } from '@angular/router';
import { BookService, Book } from '../../services/book.service';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-book-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './book-details.component.html',
  styleUrl: './book-details.component.css'
})
export class BookDetailsComponent implements OnInit {
  book: Book | null = null;
  loading = true;
  error = '';
  addingToCart = false;

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private bookService = inject(BookService);
  private cartService = inject(CartService);

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = parseInt(idParam, 10);
      this.loadBook(id);
    } else {
      this.error = 'Invalid book ID.';
      this.loading = false;
    }
  }

  loadBook(id: number) {
    this.bookService.getBookById(id).subscribe({
      next: (data) => {
        this.book = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Book not found. It may have been removed.';
        this.loading = false;
      }
    });
  }

  addToCart() {
    if (!this.book) return;
    
    this.addingToCart = true;
    this.cartService.addToCart(this.book.id, 1).subscribe({
      next: () => {
        // After adding successfully, refresh the cart count
        this.cartService.getCart().subscribe();
        this.router.navigate(['/cart']);
      },
      error: (err) => {
        console.error('Failed to add to cart', err);
        alert('Failed to add to cart. Please make sure you are logged in.');
        this.addingToCart = false;
      }
    });
  }
}
