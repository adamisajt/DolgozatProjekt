using DolgozatProjekt;
using NUnit.Framework;
using System;

namespace DolgozatProject.Tests
{

    public class DolgozatTest
    {
        private Dolgozat d = null!;

        [SetUp]
        public void Setup()
        {
            d = new Dolgozat();
        }

        [Test]
        public void PontFelvesz_HelyesErtek()
        {
            d.PontFelvesz(50);
            Assert.That(d.pontok.Count, Is.EqualTo(1));
        }
        [Test]
        public void MindenkiMegirta_Teljesitett()
        {
            d.PontFelvesz(50);
            d.PontFelvesz(70);
            Assert.That(d.MindenkiMegirta(), Is.True);
        }
        [Test]
        public void PontFelvesz_ErvenytelenErtek()
        {
            Assert.Throws<ArgumentException>(() => d.PontFelvesz(150));
        }
        
        [Test]
        public void Bukas_SzamolCsakMegirtat()
        {
            d.PontFelvesz(10);
            d.PontFelvesz(-1);
            d.PontFelvesz(40);
            Assert.That(d.Bukas, Is.EqualTo(2));
        }
        [Test]
        public void Gyanus_TobbKivaloMintMegengedett()
        {
            d.PontFelvesz(85);
            d.PontFelvesz(90);
            d.PontFelvesz(75);
            Assert.That(d.Gyanus(1), Is.True);

        }
        [Test]
        public void Gyanus_NegativKivalokSzama()
        {
            Assert.Throws<ArgumentException>(() => d.Gyanus(-2));
        }
        [Test]
        public void Ervenytelen_VanErvenytelenPont()
        {
            d.PontFelvesz(50);
            d.PontFelvesz(-1);
            d.PontFelvesz(70);
            Assert.That(d.Ervenytelen, Is.False);
        }
        [Test]
        public void Ervenytelen_NincsErvenytelenPont()
        {
            d.PontFelvesz(50);
            d.PontFelvesz(70);
            Assert.That(d.Ervenytelen, Is.False);
        }
        

        
       
    }
}
