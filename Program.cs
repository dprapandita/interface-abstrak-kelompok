using GrabApp.Core;

Penumpang penumpang = new Penumpang("Jokowi");
Mitra mitra = new Mitra("Prabowo");

GrabRide grabRide = new GrabRide();

grabRide.TampilkanLayanan();
penumpang.PesanPerjalanan(mitra, grabRide, 5);