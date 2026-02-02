// Importa utilidades para testing de Angular
import { ComponentFixture, TestBed } from '@angular/core/testing';

// Importa el componente que se va a probar
import { HomeComponent } from './home.component';

// Define el bloque de pruebas para HomeComponent
describe('HomeComponent', () => {

  // Define variables accesibles en todo el bloque de pruebas
  let component: HomeComponent;
  let fixture: ComponentFixture<HomeComponent>;

  // Ejecuta esto antes de cada prueba
  beforeEach(async () => {
    // Configura el entorno de pruebas de Angular para este componente
    await TestBed.configureTestingModule({
      imports: [HomeComponent] // En Angular standalone se importa directamente el componente
    })
    .compileComponents(); // Compila los componentes declarados en el entorno de pruebas

    // Crea la instancia del componente y su fixture (envoltorio del DOM de pruebas)
    fixture = TestBed.createComponent(HomeComponent);
    component = fixture.componentInstance;

    // Dispara detección de cambios (como el renderizado)
    fixture.detectChanges();
  });

  // Prueba básica: verifica que el componente se haya creado correctamente
  it('should create', () => {
    expect(component).toBeTruthy(); // Espera que el componente exista (no sea null o undefined)
  });
});
