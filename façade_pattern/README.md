## Façade pattern
Wrapper de objetos, parecido al adapter pero el objetivo del façade es simplificar la interfaz. Este patrón esconde la complejidad de una o más clases detrás de una fachada. 

![facade pattern class diagram](../_images/excalidraw/facade_pattern_background.png)

*code example - how to use it*
~~~ csharp
var dvdPlayer = new DvdPlayer();
var lights = new TheaterLights();
var projector = new Projector();

// la fachada recibe todas las piezas
IHomeTheaterFacade homeTheater = new HomeTheaterFacade(dvdPlayer, projector, lights);

// y el cliente solo llama a un método en vez de encender cada cosa
homeTheater.WatchMovie("something");
homeTheater.EndMovie();
~~~

*la fachada por dentro*
~~~ csharp
public void WatchMovie(string movie)
{
  _dvdPlayer.On();
  _projector.On();
  _projector.TvMode();
  _theaterLights.Off();
  _dvdPlayer.Play();
}
~~~
