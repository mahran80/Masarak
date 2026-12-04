import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe, it, expect, beforeEach, afterEach, vi } from 'vitest';
import { LandingPageComponent } from './landing';

function createMediaQueryList(matches: boolean): MediaQueryList {
  return {
    matches,
    media: '',
    onchange: null,
    addListener: vi.fn(),
    removeListener: vi.fn(),
    addEventListener: vi.fn(),
    removeEventListener: vi.fn(),
    dispatchEvent: vi.fn(() => false),
  };
}

describe('LandingPageComponent', () => {
  const originalMatchMedia = window.matchMedia;
  const originalIntersectionObserver = window.IntersectionObserver;
  const originalRequestAnimationFrame = window.requestAnimationFrame;

  let fixture: ComponentFixture<LandingPageComponent> | null = null;
  let preExistingFontElement: HTMLElement | null = null;
  let preExistingFontParent: Node | null = null;
  let preExistingFontNextSibling: ChildNode | null = null;
  let testOwnedFontElement: HTMLElement | null = null;

  beforeEach(async () => {
    preExistingFontElement =
      document.getElementById('masarak-landing-fonts');
    preExistingFontParent = preExistingFontElement?.parentNode ?? null;
    preExistingFontNextSibling =
      preExistingFontElement?.nextSibling ?? null;

    preExistingFontElement?.remove();
    testOwnedFontElement = null;

    await TestBed.configureTestingModule({
      imports: [LandingPageComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  afterEach(() => {
    try {
      fixture?.destroy();
    } finally {
      fixture = null;

      try {
        testOwnedFontElement?.remove();
        testOwnedFontElement = null;

        if (preExistingFontElement && preExistingFontParent) {
          const nextSibling =
            preExistingFontNextSibling?.parentNode === preExistingFontParent
              ? preExistingFontNextSibling
              : null;

          preExistingFontParent.insertBefore(
            preExistingFontElement,
            nextSibling,
          );
        }
      } finally {
        vi.useRealTimers();
        window.matchMedia = originalMatchMedia;
        window.IntersectionObserver = originalIntersectionObserver;
        window.requestAnimationFrame = originalRequestAnimationFrame;
      }
    }
  });

  function setupReducedMotionFixture(): ComponentFixture<LandingPageComponent> {
    window.matchMedia = vi.fn().mockImplementation((query: string) => {
      if (query.includes('prefers-reduced-motion')) {
        return createMediaQueryList(true);
      }
      return createMediaQueryList(false);
    });

    const fontId = 'masarak-landing-fonts';
    const existing = document.getElementById(fontId);
    if (!existing) {
      testOwnedFontElement = document.createElement('link');
      testOwnedFontElement.id = fontId;
      document.head.appendChild(testOwnedFontElement);
    }

    fixture = TestBed.createComponent(LandingPageComponent);
    fixture.detectChanges();
    return fixture;
  }

  it('should create LandingPageComponent and render RTL, light theme, and hero title', () => {
    const f = setupReducedMotionFixture();
    const component = f.componentInstance;
    const nativeElement = f.nativeElement as HTMLElement;

    expect(component).toBeInstanceOf(LandingPageComponent);
    expect(nativeElement.getAttribute('dir')).toBe('rtl');
    expect(nativeElement.getAttribute('data-theme')).toBe('light');

    const heroTitle = nativeElement.querySelector('.ml-hero-title');
    expect(heroTitle).not.toBeNull();
    const currentSlide = component.t().hero.slides[component.activeSlide()];
    expect(heroTitle?.textContent).toContain(currentSlide.title);
    expect(heroTitle?.textContent).toContain(currentSlide.highlight);
  });

  it('should render all hero slide images with matching src attributes', () => {
    const f = setupReducedMotionFixture();
    const component = f.componentInstance;
    const nativeElement = f.nativeElement as HTMLElement;

    const images = nativeElement.querySelectorAll<HTMLImageElement>('.ml-hero-slide-image');
    expect(images.length).toBe(component.media.heroImages.length);

    images.forEach((img, idx) => {
      expect(img.getAttribute('src')).toBe(component.media.heroImages[idx]);
    });
  });

  it('should toggle mobile navigation panel and aria-expanded on burger click', () => {
    const f = setupReducedMotionFixture();
    const nativeElement = f.nativeElement as HTMLElement;

    const burger = nativeElement.querySelector<HTMLButtonElement>('.ml-burger');
    expect(burger).not.toBeNull();
    expect(burger?.getAttribute('aria-expanded')).toBe('false');
    expect(nativeElement.querySelector('.ml-mobile-panel')).toBeNull();

    burger?.click();
    f.detectChanges();

    expect(burger?.getAttribute('aria-expanded')).toBe('true');
    expect(nativeElement.querySelector('.ml-mobile-panel')).not.toBeNull();

    burger?.click();
    f.detectChanges();

    expect(burger?.getAttribute('aria-expanded')).toBe('false');
    expect(nativeElement.querySelector('.ml-mobile-panel')).toBeNull();
  });

  it('should toggle initial FAQ closed and expand another item with matching DOM state', () => {
    const f = setupReducedMotionFixture();
    const component = f.componentInstance;
    const nativeElement = f.nativeElement as HTMLElement;

    const faqItems = nativeElement.querySelectorAll('.ml-faq-item');
    const faqButtons = nativeElement.querySelectorAll<HTMLButtonElement>('.ml-faq-question');

    expect(component.openFaqIndex()).toBe(0);
    expect(faqItems[0].classList.contains('is-open')).toBe(true);
    expect(faqButtons[0].getAttribute('aria-expanded')).toBe('true');
    expect(faqItems[1].classList.contains('is-open')).toBe(false);
    expect(faqButtons[1].getAttribute('aria-expanded')).toBe('false');

    // Toggle FAQ 0 closed
    faqButtons[0].click();
    f.detectChanges();

    expect(component.openFaqIndex()).toBeNull();
    expect(faqItems[0].classList.contains('is-open')).toBe(false);
    expect(faqButtons[0].getAttribute('aria-expanded')).toBe('false');

    // Toggle FAQ 1 open
    faqButtons[1].click();
    f.detectChanges();

    expect(component.openFaqIndex()).toBe(1);
    expect(faqItems[1].classList.contains('is-open')).toBe(true);
    expect(faqButtons[1].getAttribute('aria-expanded')).toBe('true');
    expect(faqItems[0].classList.contains('is-open')).toBe(false);
    expect(faqButtons[0].getAttribute('aria-expanded')).toBe('false');
  });

  it('should wrap hero images when navigating previous and next', () => {
    const f = setupReducedMotionFixture();
    const component = f.componentInstance;

    expect(component.activeHeroImage()).toBe(0);

    component.previousHeroImage();
    f.detectChanges();
    expect(component.activeHeroImage()).toBe(component.media.heroImages.length - 1);

    component.nextHeroImage();
    f.detectChanges();
    expect(component.activeHeroImage()).toBe(0);
  });

  it('should advance slides with timers and clean up observer when reduced motion is disabled', () => {
    vi.useFakeTimers();
    const baselineTimerCount = vi.getTimerCount();

    const disconnectSpy = vi.fn();
    const observeSpy = vi.fn();
    const unobserveSpy = vi.fn();

    class MockIntersectionObserver {
      observe = observeSpy;
      unobserve = unobserveSpy;
      disconnect = disconnectSpy;
    }
    window.IntersectionObserver = MockIntersectionObserver as any;
    window.requestAnimationFrame = vi.fn(() => 1);

    window.matchMedia = vi.fn().mockImplementation((query: string) => {
      if (query.includes('prefers-reduced-motion')) {
        return createMediaQueryList(false);
      }
      return createMediaQueryList(true);
    });

    const fontId = 'masarak-landing-fonts';
    const existing = document.getElementById(fontId);
    if (!existing) {
      testOwnedFontElement = document.createElement('link');
      testOwnedFontElement.id = fontId;
      document.head.appendChild(testOwnedFontElement);
    }

    fixture = TestBed.createComponent(LandingPageComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    expect(component.activeHeroImage()).toBe(0);
    expect(component.activeSlide()).toBe(0);

    // Advance 5000 ms for hero image transition
    vi.advanceTimersByTime(5000);
    expect(component.activeHeroImage()).toBe(1);

    // Advance another 1500 ms (total 6500 ms) for text slide transition
    vi.advanceTimersByTime(1500);
    expect(component.activeSlide()).toBe(1);

    // Destroy fixture to assert observer disconnect and timer cleanup
    fixture.destroy();
    fixture = null;

    expect(disconnectSpy).toHaveBeenCalled();
    expect(vi.getTimerCount()).toBe(baselineTimerCount);
  });

  it(
    'should isolate browser fixture by skipping external font injection and autoplay in reduced-motion mode',
    () => {
      vi.useFakeTimers();

      const f = setupReducedMotionFixture();
      const component = f.componentInstance;
      const ownedFontElement = testOwnedFontElement;

      expect(ownedFontElement).not.toBeNull();
      expect(ownedFontElement?.tagName).toBe('LINK');
      expect(ownedFontElement?.getAttribute('href')).toBeNull();
      expect(ownedFontElement?.isConnected).toBe(true);
      expect(document.getElementById('masarak-landing-fonts'))
        .toBe(ownedFontElement);

      expect(component.activeHeroImage()).toBe(0);
      expect(component.activeSlide()).toBe(0);

      vi.advanceTimersByTime(6500);
      f.detectChanges();

      expect(component.activeHeroImage()).toBe(0);
      expect(component.activeSlide()).toBe(0);
      expect(ownedFontElement?.getAttribute('href')).toBeNull();

      f.destroy();
      fixture = null;

      expect(ownedFontElement?.isConnected).toBe(false);
    },
  );
});
