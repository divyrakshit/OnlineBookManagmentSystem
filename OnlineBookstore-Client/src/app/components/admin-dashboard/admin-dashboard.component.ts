import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BookService, Book } from '../../services/book.service';
import { UserService, User } from '../../services/user.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.css'
})
export class AdminDashboardComponent implements OnInit {
  activeTab: 'books' | 'users' = 'books';
  
  books: Book[] = [];
  users: User[] = [];
  loading = true;

  // For Add/Edit Form
  showForm = false;
  isEditMode = false;
  currentBook: any = { title: '', author: '', price: 0, description: '', imageUrl: '' };

  private bookService = inject(BookService);
  private userService = inject(UserService);

  ngOnInit() {
    this.loadBooks();
  }

  setTab(tab: 'books' | 'users') {
    this.activeTab = tab;
    this.showForm = false;
    if (tab === 'books') {
      this.loadBooks();
    } else {
      this.loadUsers();
    }
  }

  // --- BOOK CRUD ---
  loadBooks() {
    this.loading = true;
    this.bookService.getBooks().subscribe({
      next: (data) => {
        this.books = data;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
      }
    });
  }

  openAddForm() {
    this.isEditMode = false;
    this.currentBook = { title: '', author: '', price: 0, description: '', imageUrl: '' };
    this.showForm = true;
  }

  openEditForm(book: Book) {
    this.isEditMode = true;
    this.currentBook = { ...book };
    this.showForm = true;
  }

  cancelForm() {
    this.showForm = false;
  }

  saveBook() {
    if (this.isEditMode) {
      this.bookService.updateBook(this.currentBook.id, this.currentBook).subscribe({
        next: () => {
          this.loadBooks();
          this.showForm = false;
        },
        error: (err) => alert('Failed to update book.')
      });
    } else {
      this.bookService.addBook(this.currentBook).subscribe({
        next: () => {
          this.loadBooks();
          this.showForm = false;
        },
        error: (err) => alert('Failed to add book.')
      });
    }
  }

  deleteBook(id: number) {
    if (confirm('Are you sure you want to delete this book?')) {
      this.bookService.deleteBook(id).subscribe({
        next: () => {
          this.books = this.books.filter(b => b.id !== id);
        },
        error: (err) => alert('Failed to delete book.')
      });
    }
  }

  // --- USER CRUD ---
  loadUsers() {
    this.loading = true;
    this.userService.getUsers().subscribe({
      next: (data) => {
        this.users = data;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
      }
    });
  }

  updateUserRole(user: User, event: any) {
    const newRole = event.target.value;
    this.userService.updateUserRole(user.id, newRole).subscribe({
      next: () => user.role = newRole,
      error: (err) => {
        alert('Failed to update role.');
        event.target.value = user.role; // Revert
      }
    });
  }

  deleteUser(id: number) {
    if (confirm('Are you sure you want to delete this user? This cannot be undone.')) {
      this.userService.deleteUser(id).subscribe({
        next: () => {
          this.users = this.users.filter(u => u.id !== id);
        },
        error: (err) => alert('Failed to delete user.')
      });
    }
  }
}
