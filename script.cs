function buka(){
  document.querySelector('.cover').style.display="none";
  document.querySelector('.isi').style.display="block";
}

// baca nama tamu dari link
const url = new URL(window.location);
const nama = url.searchParams.get("to");

if(nama){
  document.getElementById("tamu").innerText = nama;
}

// countdown
var nikah = new Date("Aug 20, 2025 09:00:00").getTime();

setInterval(function(){

var now = new Date().getTime();
var jarak = nikah - now;

var hari = Math.floor(jarak/(1000*60*60*24));

document.getElementById("countdown").innerHTML =
hari + " hari menuju acara";

},1000);
