using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class ListaEnlazadaS
    {
        public NodoS? primero;
        public NodoS? ultimo;

        public ListaEnlazadaS(){
            primero = null;
            ultimo = null;
        }
        private void AgregarInicio(Carro c){
            NodoS nuenodo = new NodoS(c);
            if (primero == null){
                primero = nuenodo;
                ultimo = nuenodo;
            } else{
                nuenodo.siguiente = primero;
                primero.anterior = nuenodo;
                primero = nuenodo;
            }
        }
        
        private void AgregarFinal(Carro c){
            NodoS nuenodo = new NodoS(c);
            if (ultimo == null){
                primero = ultimo = nuenodo;
            }else{
                ultimo.siguiente = nuenodo;
                nuenodo.anterior=ultimo;
                ultimo= nuenodo;
            }
        }
    
        public void AgregaDosCarros(string marca1, int puertas1, double ccmotor1,string marca2, int puertas2, double ccmotor2){
            Carro c1 = new Carro(marca1, puertas1, ccmotor1);
            Carro c2 = new Carro(marca2, puertas2, ccmotor2);
            AgregarInicio(c1);
            AgregarFinal(c2);
        }

        public override string ToString(){
            StringBuilder sb = new StringBuilder();
            NodoS actual = primero;
            int idx = 1;
            while (actual != null){
                sb.AppendLine($"{idx}.{actual.dato.marca} de {actual.dato.puertas} puertas ({actual.dato.ccmotor}cc)");
                actual = actual.siguiente;
                idx++;
            }
            return sb.ToString();
        }

        public ListaEnlazadaS ListaSegunPuerta(int min, int max){
            ListaEnlazadaS res = new ListaEnlazadaS();
            NodoS actual = primero;
            while (actual != null){
                if (actual.dato.puertas >= min && actual.dato.puertas <= max){
                    res.AgregarFinal(new Carro(actual.dato.marca, actual.dato.puertas, actual.dato.ccmotor));
                }
                actual = actual.siguiente;
            }
            return res;
        }

       public void QuitaPenultimoCarro(){
            if (primero == null) {
                return;
            } else if (primero == ultimo) {
                primero = null;
                ultimo = null;
                return;
            }
            NodoS penultimo = ultimo.anterior;
            if (penultimo == primero){
                primero = ultimo;
                ultimo.anterior = null;
                return;
            }
            NodoS previo=penultimo.anterior;
            previo.siguiente = ultimo;
            ultimo.anterior = previo;
        }
        public ListaEnlazadaS MezclaParImpar(ListaEnlazadaS segunda){
            ListaEnlazadaS res = new ListaEnlazadaS();
            int pos = 0;
            NodoS pri = this.primero;
            NodoS seg = segunda.primero;
            while (pri != null || seg != null) {
                
                if (pos % 2 > 0 && pri != null) {//impar
                    res.AgregarFinal(new Carro(pri.dato.marca, pri.dato.puertas, pri.dato.ccmotor));
                    //Console.WriteLine(pos + " " + pri.dato);
                    pri = pri.siguiente;
                    if (seg != null) {
                        seg = seg.siguiente;
                    }
                }else if (pos % 2 > 0 && pri == null) {
                    if (seg != null) {
                        seg = seg.siguiente;
                    }
                }
                if (pos % 2 == 0 && seg != null) {//par
                    res.AgregarFinal(new Carro(seg.dato.marca, seg.dato.puertas, seg.dato.ccmotor));
                    //Console.WriteLine(pos + " " + seg.dato);
                    seg = seg.siguiente;
                    if (pri != null) {
                        pri = pri.siguiente;
                    }
                } else if (pos % 2 > 0 && seg == null) {
                    if (pri != null) {
                        pri = pri.siguiente;
                    }
                }
                pos++;
            }

            return res;
        }
    }
}
