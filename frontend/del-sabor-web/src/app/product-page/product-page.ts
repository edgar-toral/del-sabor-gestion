import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { timeout } from 'rxjs';

type Page = 'products' | 'recipes';
@Component({ selector: 'app-product-page', imports: [CommonModule, FormsModule], templateUrl: './product-page.html', styleUrls: ['../catalog-page/catalog-page.scss', './product-page.scss'] })
export class ProductPageComponent implements OnInit {
  page!: Page; rows:any[]=[]; categories:any[]=[]; supplies:any[]=[]; units:any[]=[]; active=true; search=''; busy=false; error=''; formError=''; showForm=false; editing:any; form:any={};
  constructor(private route:ActivatedRoute, private http:HttpClient) {}
  get title(){return this.page==='products'?'Productos':'Recetas';} get singular(){return this.page==='products'?'producto':'receta';} get endpoint(){return this.page==='products'?'/api/erp/productos':'/api/erp/recetas';}
  ngOnInit(){this.page=this.route.snapshot.data['page'];this.lookups();this.load();}
  get(url:string){return this.http.get<any[]>(url).pipe(timeout(10000));}
  lookups(){this.get('/api/catalogos/categorias-producto?active=true').subscribe(x=>this.categories=x);this.get('/api/erp/insumos?active=true').subscribe(x=>this.supplies=x);this.get('/api/catalogos/unidades-medida?active=true').subscribe(x=>this.units=x);}
  load(){this.busy=true;this.error='';this.get(`${this.endpoint}?active=${this.active}`).subscribe({next:x=>{this.rows=x.filter(r=>!this.search||JSON.stringify(r).toLowerCase().includes(this.search.toLowerCase()));this.busy=false;},error:e=>this.fail(e)});}
  open(row?:any){this.editing=row;this.form=row?{...row,ingredientes:[]} : this.defaults();this.formError='';this.showForm=true;if(row&&this.page==='recipes')this.http.get<any>(`${this.endpoint}/${row.recetaId}`).subscribe(x=>this.form={...x.receta,ingredientes:x.ingredientes});}
  defaults(){return this.page==='products'?{categoriaProductoId:'',nombre:'',descripcion:'',tipoProducto:'Estandar',esPersonalizable:false,tiempoPreparacionMin:''}:{nombre:'',descripcion:'',rendimientoCantidad:1,unidadRendimiento:'Pieza',tiempoPreparacionMin:'',version:1,ingredientes:[]};}
  close(){this.showForm=false;this.editing=null;this.form={};this.formError='';}
  save(){const id=this.editing?.[this.page==='products'?'productoId':'recetaId'];const body=this.payload();this.busy=true;const request=id?this.http.put(`${this.endpoint}/${id}`,body):this.http.post(this.endpoint,body);request.pipe(timeout(10000)).subscribe({next:()=>{this.close();this.load();},error:e=>{this.busy=false;this.formError=this.message(e);}});}
  payload(){if(this.page==='products')return{...this.form,categoriaProductoId:+this.form.categoriaProductoId,tiempoPreparacionMin:this.form.tiempoPreparacionMin===''?null:+this.form.tiempoPreparacionMin};return{...this.form,rendimientoCantidad:+this.form.rendimientoCantidad,tiempoPreparacionMin:this.form.tiempoPreparacionMin===''?null:+this.form.tiempoPreparacionMin,version:+this.form.version,ingredientes:this.form.ingredientes.map((x:any)=>({...x,insumoId:+x.insumoId,unidadMedidaId:+x.unidadMedidaId,cantidad:+x.cantidad}))};}
  toggle(row:any){const id=row[this.page==='products'?'productoId':'recetaId'];this.http.patch(`${this.endpoint}/${id}/toggle-active`,{}).subscribe({next:()=>this.load(),error:e=>this.fail(e)});}
  addIngredient(){this.form.ingredientes.push({insumoId:'',unidadMedidaId:'',cantidad:1,esOpcional:false,observaciones:''});}
  removeIngredient(i:number){this.form.ingredientes.splice(i,1);}
  changeActive(value:string){this.active=value==='true';this.load();}
  id(row:any){return String(row[this.page==='products'?'productoId':'recetaId']).padStart(5,'0');}
  fail(e:any){this.busy=false;this.error=this.message(e);} message(e:any){return e?.error?.detail||e?.error?.title||'No fue posible completar la operación.';}
}
