using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

namespace StateMachineTest.scripts
{
    internal class Audio
    {

        private List<SoundEffectInstance> effectInstances;
        private List<Song> songs;

        public Audio (ContentManager cm)
        {
            LoadContent(cm);
        }

        private void LoadContent(ContentManager cm)
        {
            List<SoundEffect> sfx = new List<SoundEffect>();
            effectInstances = new List<SoundEffectInstance>();

            sfx.Add(cm.Load<SoundEffect>("footstep_concrete_003"));
            sfx.Add(cm.Load<SoundEffect>("footstep08"));
            sfx.Add(cm.Load<SoundEffect>("jump1"));
            sfx.Add(cm.Load<SoundEffect>("error3"));

            for (int i = 0; i < sfx.Count; i++)
            {
                effectInstances.Add(sfx[i].CreateInstance());
            }

            songs = new List<Song>();

            Song song = cm.Load<Song>("Farm Frolics");
            songs.Add(song);
            song = cm.Load<Song>("Mission Plausible");
            songs.Add(song);
            song = cm.Load<Song>("Sad Descent");
            songs.Add(song);

        }

        public void PlaySFX(float vol, int index)
        {
            effectInstances[index].Volume = vol;
            effectInstances[index].Play();
        }

        public void PlaySong(int index, bool loop, float volume = 0.25f)
        {
            MediaPlayer.Volume = volume;
            MediaPlayer.IsRepeating = loop;
            MediaPlayer.Play(songs[index]);
        }

    }
}
