using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Casino
{
    /*
  * =========================================================================
  * CONTROL DE JUGADORES - PROYECTO CASINO (EDICIÓN MIGAJERA & BALADAS)
  * =========================================================================
  * HIMNO PRINCIPAL:
  * ★ "Lo que soy" - Los Vaguens
  *   ("Yo soy solamente lo que soy, ni más, ni menos, solo eso soy...
  *     Y soy solamente un perdedor, pronto seré un ganador")
  * 
  * ESPECIAL MON LAFERTE - SELECCIÓN MIGAJERA OFICIAL:
  * 💔 Tu Falta de Querer ("Ven y cuéntame la verdad, ten piedad...")
  * 💔 Mi Buen Amor ("¿Cómo se supone que te deje ir?...")
  * 💔 Si Tú Me Quisieras ("Si tú me quisieras un poquito nada más...")
  * 💔 Amor Completo ("Te amo y más de lo que puedes imaginar...")
  * 💔 Antes de Ti ("Antes de ti no había nada...")
  * 💔 Tormento ("Me vuelvo loca si no estás...")
  * 💔 Pa' Dónde Se Fue ("¿Pa' dónde se fue el amor que me jurabas?...")
  * 💔 Vuelve Por Favor ("Vuelve por favor, que me muero de dolor...")
  * 💔 Orgasmo Para Dos | Flaco | Cristal | La Trenza | El Cristal
  * 💔 Se Me Va a Quemar el Corazón | Funeral | Algo Es Mejor | Química Mayor
  * 
  * LOS VAGUENS:
  * - Lo que soy | Labios Carmín | California | Penurias | Cómplices
  * - Al Despertar | El Olvido | ¿Quién Ganó? | Nuestro Último Adiós | Vuelve
  * 
  * CLÁSICOS Y VIBRAS:
  * - Rocío Dúrcal: La gata bajo la lluvia
  * - The Weeknd: Blinding Lights, Starboy, Save Your Tears, After Hours, Die For You, The Hills
  * - Kenny G: Songbird, Forever in Love, Silhouette, Havana, Going Home
  * - Kali Uchis: Telepatía, Moonlight, After The Storm, Igual Que Un Ángel, Loner
  * 
  * ÁLBUM COMPLETO: DATA - Tainy (20 Tracks):
  * 01. Obstáculo | 02. PASIEMPRE | 03. Todavía | 04. FANTASMA | AVC
  * 05. MOJABI GHOST | 06. 11 Y ONCE | 07. desde las 10 (KANY'S INTERLUDE)
  * 08. mañana | 09. BUENOS AIRES | 10. COLMILLO | 11. LA BABY | 12. me jodi...
  * 13. VOLVER | 14. EN VISTO | 15. Lo Siento BB:/ | 16. si preguntas por mi
  * 17. Sci-Fi | 18. CORLEONE INTERLUDE | 19. PARANORMAL | 20. SACRIFICIO
  * 
  * ÁLBUM COMPLETO: DeBÍ TiRAR MáS FOToS (DtMF) - Bad Bunny (17 Tracks):
  * 01. NUEVAYoL | 02. VOY A LLeVARTE PA PR | 03. BAILE INoLVIDABLE
  * 04. PERFuMITO NUEVO | 05. WELTiTA | 06. VeLDÁ | 07. EL CLúB
  * 08. KETU TeCRÉ | 09. BOKeTE | 10. KLOuFRENS | 11. TURiSTA
  * 12. CAFé CON RON | 13. PIToRRO DE COCO | 14. LO QUE LE PASÓ A HAWAii
  * 15. EoO | 16. DtMF | 17. LA MuDANZA
  * =========================================================================
  */
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // BOTÓN RULETA - button2
        private void button2_Click(object sender, EventArgs e)
        {
            Ruleta formulario = new Ruleta();
            this.Hide();
            formulario.ShowDialog(); // Espera a que cierres la Ruleta
            this.Show(); // Y regresa al menú
        }

        // BOTÓN JUGADORES - button3 - ESTE ERA EL QUE FALLABA
        private void button3_Click(object sender, EventArgs e)
        {
            ControldeJugadores pantallaJugadores = new ControldeJugadores();
            this.Hide();
            pantallaJugadores.ShowDialog(); // Espera a que cierres Jugadores
            this.Show(); // Y regresa al menú
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        // BOTÓN HISTORIAL
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            historial ventanaHistorial = new historial();
            this.Hide();
            ventanaHistorial.ShowDialog();
            this.Show();
        }

        // BOTÓN AUTORES - button4
        private void button4_Click(object sender, EventArgs e)
        {
            Form2 autores = new Form2();
            this.Hide();
            autores.ShowDialog();
            this.Show();
        }
    }
}