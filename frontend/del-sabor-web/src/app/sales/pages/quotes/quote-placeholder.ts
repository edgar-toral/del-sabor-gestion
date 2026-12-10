import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({ selector: 'app-quote-placeholder', imports: [RouterLink], styleUrl: './quotes.scss', template: `<section class="page"><p class="eyebrow">Ventas · Cotizaciones</p><h1>{{ edit ? 'Editar cotización' : 'Nueva cotización' }}</h1><p>El formulario estará disponible en la siguiente etapa.</p><a routerLink="/ventas/cotizaciones">Volver a cotizaciones</a></section>` })
export class QuotePlaceholderComponent { readonly edit = inject(ActivatedRoute).snapshot.data['edit'] === true; }
