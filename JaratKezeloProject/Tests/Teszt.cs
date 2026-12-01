using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;


namespace JaratKezeloProject.Tests
{
    [TestFixture]
    internal class Teszt
    {

        JaratKezelo jk;
        
        [SetUp]
        public void Setup()
        {
            jk = new JaratKezelo();
            //jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
        }


       
        [Test]
        public void SikersHozzadas()
        {
            Assert.That(() => jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0)), Throws.Nothing);
        }

        [Test]
        public void EgyediAznosito()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            Assert.That(() => jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0)), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void KesesHozzaadas()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            Assert.That(() => jk.Keses("WD40", 30), Throws.Nothing);
        }

        [Test]
        public void NegativKesesSzumma()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            Assert.That(() => jk.Keses("WD40", -12), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void KesesAlapbolNulla()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            Assert.That(jk.MikorIndul("WD40"), Is.EqualTo(new DateTime(2026, 12, 24, 14, 30, 0)));
        }

        [Test]
        public void MikorIndulNemLetezoJarat()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            Assert.That(() => jk.MikorIndul("WD52"), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void Keses()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            jk.Keses("WD40", 10);
            Assert.That(jk.MikorIndul("WD40"), Is.EqualTo(new DateTime(2026, 12, 24, 14, 40, 0)));
        }


        [Test]
        public void Repuloter()
        {
            jk.UjJarat("WD40", "Budapest", "Tokyo", new DateTime(2026, 12, 24, 14, 30, 0));
            Assert.That(jk.JaratokRepuloterrol("Budapest"), Contains.Item("Budapest"));
        }
    }
}
