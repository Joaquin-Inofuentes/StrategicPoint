const COMUN={theme:'dusk',fill:2.1,exposure:1.18,rim:2.4,glow:.5,outline:2,aura:12,bgdim:.92,sat:1.18,yaw:.55,fov:28,vig:.45};
const POR={main:{pose:'strafe',pt:.37,dist:5.2,camy:.8,looky:1.12,hx:.67,logo:1.12,blur:2},header:{pose:'strafe',pt:.37,dist:5.2,camy:.8,looky:1.12,hx:.69,logo:1.1,blur:2},
 small:{pose:'ready',pt:.2,dist:5.6,camy:1.1,looky:1.2,hx:.84,logo:.95,blur:3},vertical:{pose:'ready',pt:.2,dist:5.4,camy:.9,looky:1.05,logo:1,blur:2},
 library:{pose:'ready',pt:.2,dist:6,camy:.9,looky:1.0,logo:1,blur:2},icon:{pose:'ready',pt:.2,chin:1,yaw:.45,fov:30,dist:5.4,looky:1.2,lookx:-1.1,camy:1.0,exposure:1.3,fill:2.4,outline:4,aura:6,blur:5,bgdim:.6},
 hero:{pose:'strafe',pt:.37,dist:6.6,camy:.9,looky:1.15,hx:.62,fov:30,blur:1}};
// Auditoria: el heroe dispara de tres cuartos con la cara a la vista (antes el casco la tapaba) y el medico queda lejos del titulo. Se aplica al final.
const H={pose:'fire',pt:.3,yaw:.8,chin:1},R=[[1.9,-2.2],[3.2,-4.2]];
const AUD={main:{...H,dist:4.6,camy:.7,looky:1.25,hx:.69,logo:1,sq:[[-.95,-3.7],...R]},header:{...H,dist:4.3,camy:.75,looky:1.22,hx:.72,logo:1.05,sq:[[-.85,-4.4],...R]},
 small:{...H,dist:3.4,camy:1,looky:1.3,hx:.84},vertical:{...H,dist:6.1,camy:.8,looky:.95,sq:[[-1.3,-2.6],[1.6,-2.2],[2.9,-4.2]]},library:{...H,dist:6.5,camy:.8,looky:.92,sq:[[-1.3,-2.6],[1.6,-2.2],[2.9,-4.2]]},
 icon:{...H,lookx:-.9,dist:5.9},hero:{...H,dist:4.9,camy:.8,hx:.6,sq:[[-1.4,-3.4],...R]}};
module.exports={COMUN,POR,AUD};
