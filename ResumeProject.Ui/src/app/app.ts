import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

interface Product {
  name: string;
  price: number;
  stock: number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class AppComponent implements OnInit {
  private http = inject(HttpClient);

  // Define Reactive Signals
  products = signal<Product[]>([]);
  cart = signal<Product[]>([]);

  // Computed values automatically update when the cart updates
  cartTotal = computed(() =>
    this.cart().reduce((sum, item) => sum + item.price, 0)
  );

  ngOnInit() {
    this.fetchProducts();
  }

  fetchProducts() {
    // Make sure your backend API is running in your other Visual Studio window!
    this.http.get<Product[]>('https://localhost:7047/products')
      .subscribe({
        next: (data) => this.products.set(data),
        error: (err) => console.error('API Error: Is your backend running on port 7047?', err)
      });
  }

  addToCart(product: Product) {
    // 1. Count how many of this specific item are already in the cart
    const currentInCartCount = this.cart().filter(item => item.name === product.name).length;

    // 2. If the user tries to add more than the available database stock, block it
    if (currentInCartCount >= product.stock) {
      alert(`Sorry, you cannot add more than ${product.stock} units of ${product.name} to your cart.`);
      return; // Exit out of the function early
    }

    // 3. Otherwise, if there is still stock available, proceed to add the item
    if (product.stock > 0) {
      this.cart.update(currentCart => [...currentCart, product]);
    }
  }

  clearCart() {
    this.cart.set([]);
  }
}
