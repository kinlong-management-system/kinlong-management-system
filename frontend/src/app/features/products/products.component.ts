import { Component, OnInit, inject, signal } from '@angular/core';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/models';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [PageHeaderComponent],
  templateUrl: './products.component.html',
  styleUrl: './products.component.scss'
})
export class ProductsComponent implements OnInit {
  private productService = inject(ProductService);

  products = signal<Product[]>([]);
  errorMessage = signal('');

  ngOnInit() {
    this.productService.getProducts().subscribe({
      next: result => this.products.set(result),
      error: () => this.errorMessage.set('Could not load products.')
    });
  }
}
