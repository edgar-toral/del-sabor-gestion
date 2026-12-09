import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';
import { SalesChannel, SalesChannelRequest } from '../../models/sales-channel';
import { SalesChannelService } from '../../services/sales-channel.service';

@Component({ selector: 'app-sales-channels', imports: [FormsModule], templateUrl: './sales-channels.html', styleUrl: './sales-channels.scss' })
export class SalesChannelsComponent implements OnInit {
  private readonly api = inject(SalesChannelService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  channels: SalesChannel[] = [];
  loading = false; saving = false; error = ''; formError = ''; editing: SalesChannel | null = null; showForm = false;
  search = ''; statusFilter: 'all' | 'active' | 'inactive' = 'all'; feedback = ''; confirmChannel: SalesChannel | null = null;
  form: SalesChannelRequest = { nombre: '', descripcion: '', comisionPorcentaje: null };

  get filteredChannels() {
    const term = this.search.trim().toLocaleLowerCase('es');
    return this.channels.filter(channel => channel.nombre.toLocaleLowerCase('es').includes(term) &&
      (this.statusFilter === 'all' || channel.activo === (this.statusFilter === 'active')));
  }

  ngOnInit() { this.load(); }
  load() {
    this.loading = true; this.error = '';
    this.api.list().pipe(finalize(() => { this.loading = false; this.changeDetector.markForCheck(); })).subscribe({ next: items => this.channels = items, error: e => this.error = this.message(e) });
  }
  open(channel?: SalesChannel) {
    this.editing = channel ?? null; this.formError = ''; this.feedback = ''; this.showForm = true;
    this.form = channel ? { nombre: channel.nombre, descripcion: channel.descripcion, comisionPorcentaje: channel.comisionPorcentaje } : { nombre: '', descripcion: '', comisionPorcentaje: null };
  }
  save() {
    const nombre = this.form.nombre.trim();
    const commission = this.form.comisionPorcentaje;
    if (!nombre) { this.formError = 'El nombre es obligatorio.'; return; }
    if (nombre.length > 100) { this.formError = 'El nombre no puede superar 100 caracteres.'; return; }
    if ((this.form.descripcion?.length ?? 0) > 500) { this.formError = 'La descripción no puede superar 500 caracteres.'; return; }
    if (commission !== null && (!Number.isFinite(commission) || commission < 0 || commission > 100)) { this.formError = 'La comisión debe estar entre 0 y 100.'; return; }
    if (commission !== null && Math.abs(commission * 10000 - Math.round(commission * 10000)) > 1e-7) { this.formError = 'La comisión admite hasta cuatro decimales.'; return; }
    this.saving = true; this.formError = '';
    const request = { ...this.form, nombre, descripcion: this.form.descripcion?.trim() || null };
    const operation = this.editing ? this.api.update(this.editing.canalVentaId, request) : this.api.create(request);
    operation.pipe(finalize(() => { this.saving = false; this.changeDetector.markForCheck(); })).subscribe({ next: () => { this.showForm = false; this.feedback = this.editing ? 'Canal actualizado correctamente.' : 'Canal creado correctamente.'; this.load(); }, error: e => this.formError = this.message(e) });
  }
  requestStatusChange(channel: SalesChannel) { if (channel.activo) this.confirmChannel = channel; else this.setActive(channel); }
  setActive(channel: SalesChannel) {
    this.saving = true; this.error = ''; this.feedback = '';
    this.api.setActive(channel.canalVentaId, !channel.activo).pipe(finalize(() => { this.saving = false; this.changeDetector.markForCheck(); })).subscribe({ next: () => { this.confirmChannel = null; this.feedback = channel.activo ? 'Canal desactivado.' : 'Canal activado.'; this.load(); }, error: e => { this.confirmChannel = null; this.error = this.message(e); } });
  }
  private message(error: HttpErrorResponse): string {
    if (error.status === 409) return 'Ya existe un canal con este nombre.';
    if (error.status >= 400 && error.status < 500) return error.error?.detail || (error.status === 404 ? 'El canal ya no existe. Actualiza la lista.' : 'Revisa los datos e inténtalo nuevamente.');
    return error.status === 0 ? 'No fue posible conectar con el servidor.' : 'No fue posible completar la operación. Inténtalo nuevamente.';
  }
}
