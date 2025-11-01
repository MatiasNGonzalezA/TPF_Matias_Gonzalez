using System;
using System.Collections.Generic;
using tp1;

namespace tpfinal
{
    public class Estrategia
    {
        private int CalcularDistancia(string str1, string str2)
        {
            string[] strlist1 = str1.ToLower().Split(' ');
            string[] strlist2 = str2.ToLower().Split(' ');
            int distance = 1000;
            foreach (string s1 in strlist1)
            {
                foreach (string s2 in strlist2)
                {
                    distance = Math.Min(distance, Utils.calculateLevenshteinDistance(s1, s2));
                }
            }
            return distance;
        }

        public string Consulta1(ArbolGeneral<DatoDistancia> arbol)
        {
            if (arbol == null) return "";

            if (arbol.esHoja())
                return arbol.getDatoRaiz().ToString() + "\n";

            string resultado = "";
            foreach (var hijo in arbol.getHijos())
            {
                resultado += Consulta1(hijo);
            }
            return resultado;
        }

        public string Consulta2(ArbolGeneral<DatoDistancia> arbol, string camino = "")
        {
            if (arbol == null)
                return "";

            // Agregamos el dato actual al camino
            string nuevoCamino = camino + arbol.getDatoRaiz().ToString();

            // Si es hoja, devolvemos el camino completo
            if (arbol.esHoja())
                return nuevoCamino + "\n";

            string resultado = "";
            foreach (var hijo in arbol.getHijos())
            {
                // Llamada recursiva, pasando el camino actualizado
                resultado += Consulta2(hijo, nuevoCamino + " → ");
            }

            return resultado;
        }


        public string Consulta3(ArbolGeneral<DatoDistancia> arbol)
        {
            if (arbol == null) return "";

            string resultado = "";
            Queue<(ArbolGeneral<DatoDistancia>, int)> cola = new Queue<(ArbolGeneral<DatoDistancia>, int)>();
            cola.Enqueue((arbol, 0));

            int nivelActual = 0;
            resultado += "Nivel 0: ";

            while (cola.Count > 0)
            {
                var (nodo, nivel) = cola.Dequeue();

                if (nivel > nivelActual)
                {
                    nivelActual = nivel;
                    resultado += "\nNivel " + nivel + ": ";
                }

                resultado += nodo.getDatoRaiz().ToString() + " ";

                foreach (var hijo in nodo.getHijos())
                {
                    cola.Enqueue((hijo, nivel + 1));
                }
            }

            return resultado;
        }



        public void AgregarDato(ArbolGeneral<DatoDistancia> arbol, DatoDistancia datoNuevo)
        {
            if (arbol == null || datoNuevo == null) return;

            DatoDistancia datoActual = arbol.getDatoRaiz();

            // arbol vacio -> nuevo dato como raíz
            if (datoActual == null)
            {
                arbol.setDatoRaiz(datoNuevo);
                return;
            }

            // distancia entre el nodo actual y el nuevo
            int distanciaActualANuevo = CalcularDistancia(datoActual.texto, datoNuevo.texto);

            // cada hijo guarda su distancia al padre (en minuscula)
            datoNuevo.distancia = distanciaActualANuevo;

   
            ArbolGeneral<DatoDistancia> hijoConMismaDistancia = null;
            foreach (var hijo in arbol.getHijos())
            {
                DatoDistancia datoDelHijo = hijo.getDatoRaiz();
                if (datoDelHijo != null && datoDelHijo.distancia == distanciaActualANuevo)
                {
                    hijoConMismaDistancia = hijo;
                    break;
                }
            }

            if (hijoConMismaDistancia != null)
            {
                AgregarDato(hijoConMismaDistancia, datoNuevo);
            }
            else
            {
                var nuevoHijo = new ArbolGeneral<DatoDistancia>(datoNuevo);
                arbol.agregarHijo(nuevoHijo);
            }
        }

  
        public void Buscar(
            ArbolGeneral<DatoDistancia> arbol,
            string textoBuscado,
            int umbral,
            List<DatoDistancia> resultados)
        {
            if (arbol == null) return;

            DatoDistancia datoActual = arbol.getDatoRaiz();
            if (datoActual == null) return;

            int distanciaActualAConsulta = CalcularDistancia(datoActual.texto, textoBuscado);

            if (distanciaActualAConsulta <= umbral)
            {
                resultados.Add(datoActual);
      
            }

            int limiteInferior = distanciaActualAConsulta - umbral;
            int limiteSuperior = distanciaActualAConsulta + umbral;

            foreach (var hijo in arbol.getHijos())
            {
                DatoDistancia datoDelHijo = hijo.getDatoRaiz();
                if (datoDelHijo == null) continue;

                int distanciaHijoAlPadre = datoDelHijo.distancia; 

                if (distanciaHijoAlPadre >= limiteInferior && distanciaHijoAlPadre <= limiteSuperior)
                {
                    Buscar(hijo, textoBuscado, umbral, resultados);
                }
            }
        }
    }
}
