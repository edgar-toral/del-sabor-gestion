import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { QuoteDetail } from '../../models/quote';
import { QuoteService } from '../../services/quote.service';

@Component({ selector: 'app-quote-detail', imports: [RouterLink], templateUrl: './quote-detail.html', styleUrl: './quotes.scss' })
export class QuoteDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute); private readonly api = inject(QuoteService); private readonly cd = inject(ChangeDetectorRef);
  detail: QuoteDetail | null = null; loading = true; error = ''; id = '';
  ngOnInit() { this.id = this.route.snapshot.paramMap.get('id') ?? ''; this.load(); }
  load() { this.loading = true; this.error = ''; this.api.get(this.id).subscribe({ next: result => { this.detail = result; this.loading = false; this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.error = e.status === 404 ? 'No se encontró la cotización.' : 'No fue posible cargar la cotización.'; this.loading = false; this.cd.markForCheck(); } }); }
  date(value: string | null) { if (!value) return '—'; const [y, m, d] = value.slice(0, 10).split('-'); return `${d}/${m}/${y}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
}
