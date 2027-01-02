import { describe, it, expect, beforeEach, vi } from 'vitest';
import { DiscoverCardComponent } from './discover-card.component';
import { IDiscoverCardResult } from '../../interfaces';
import { RequestType } from '../../../interfaces';
import { of, throwError } from 'rxjs';

function createComponent() {
  const mockSearchService = {
    getTvInfoWithMovieDbId: vi.fn(),
    getFullMovieDetails: vi.fn().mockReturnValue(of({})),
    getArtistInformation: vi.fn().mockReturnValue(of({})),
    getReleaseGroupArt: vi.fn().mockReturnValue(of({})),
    getAlbum: vi.fn().mockReturnValue(of({})),
  };
  const mockDialog = {
    open: vi.fn().mockReturnValue({ afterClosed: () => of(null) }),
  };
  const mockRequestService = {
    requestMovie: vi.fn().mockReturnValue(of({ result: true })),
    requestAlbum: vi.fn().mockReturnValue(of({ result: true })),
  };
  const mockMessageService = {
    send: vi.fn(),
    sendRequestEngineResultError: vi.fn(),
  };
  const mockTranslate = {
    instant: vi.fn((key: string) => key),
    currentLang: 'en',
  };

  const comp = new DiscoverCardComponent(
    mockSearchService as any,
    mockDialog as any,
    mockRequestService as any,
    mockMessageService as any,
    mockTranslate as any,
  );

  return { comp, mockSearchService, mockDialog, mockRequestService, mockMessageService, mockTranslate };
}

function makeResult(overrides: Partial<IDiscoverCardResult> = {}): IDiscoverCardResult {
  return {
    id: 123,
    posterPath: '/poster.jpg',
    url: undefined,
    title: 'Test Movie',
    type: RequestType.movie,
    available: false,
    approved: false,
    denied: false,
    requested: false,
    rating: 7.5,
    overview: 'A test movie',
    imdbid: 'tt1234567',
    background: '/bg.jpg',
    ...overrides,
  };
}

describe('DiscoverCardComponent', () => {
  describe('generateDetailsLink', () => {
    it('should return movie details link', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.movie, id: 42 });
      expect(comp.generateDetailsLink()).toBe('/details/movie/42');
    });

    it('should return tv details link', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.tvShow, id: 99 });
      expect(comp.generateDetailsLink()).toBe('/details/tv/99');
    });

    it('should return artist details link for album type', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.album, id: 'abc-123' });
      expect(comp.generateDetailsLink()).toBe('/details/artist/abc-123');
    });

    it('should use artistId for album card details link when present', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.album, id: 'album-mbid', artistId: 'artist-mbid', isArtistResult: false });
      expect(comp.generateDetailsLink()).toBe('/details/artist/artist-mbid');
    });

    it('should link artist card to artist details via its own id', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.album, id: 'artist-mbid', artistId: 'artist-mbid', isArtistResult: true });
      expect(comp.generateDetailsLink()).toBe('/details/artist/artist-mbid');
    });
  });

  describe('music cards', () => {
    it('should return artist translation key for artist results', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.album, isArtistResult: true });
      expect(comp.getTypeTranslationKey()).toBe('Common.artist');
    });

    it('should return album translation key for album results', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.album, isArtistResult: false });
      expect(comp.getTypeTranslationKey()).toBe('Common.album');
    });

    it('should not fetch release group art with an artist MBID on artist cards', () => {
      const { comp, mockSearchService } = createComponent();
      mockSearchService.getArtistInformation.mockReturnValue(of({
        name: 'Pearl Jam', startYear: '', poster: 'api/v2/search/lidarr/image/artist/483/poster.jpg', overview: 'Bio',
      }));
      comp.result = makeResult({ type: RequestType.album, id: 'artist-mbid', isArtistResult: true, posterPath: 'images/default-music-placeholder.png' });

      comp.ngOnInit();

      expect(mockSearchService.getArtistInformation).toHaveBeenCalledWith('artist-mbid');
      expect(mockSearchService.getReleaseGroupArt).not.toHaveBeenCalled();
      expect(comp.result.posterPath).toBe('api/v2/search/lidarr/image/artist/483/poster.jpg');
      expect(comp.requestable).toBe(false);
      expect(comp.fullyLoaded).toBe(true);
    });

    it('should fetch album details for request state on album cards', () => {
      const { comp, mockSearchService } = createComponent();
      mockSearchService.getAlbum.mockReturnValue(of({
        requested: false, approved: false, available: false, fullyAvailable: false, title: 'Ten', image: 'api/v2/search/lidarr/image/album/4674/cover.jpg'
      }));
      comp.result = makeResult({
        type: RequestType.album, id: 'album-mbid', artistId: 'artist-mbid',
        isArtistResult: false, posterPath: 'api/v2/search/lidarr/image/album/4674/cover.jpg', title: 'Ten',
      });

      comp.ngOnInit();

      expect(mockSearchService.getAlbum).toHaveBeenCalledWith('album-mbid');
      expect(mockSearchService.getArtistInformation).not.toHaveBeenCalled();
      expect(mockSearchService.getReleaseGroupArt).not.toHaveBeenCalled();
      expect(comp.result.posterPath).toBe('api/v2/search/lidarr/image/album/4674/cover.jpg');
      expect(comp.result.title).toBe('Ten');
      expect(comp.requestable).toBe(true);
      expect(comp.fullyLoaded).toBe(true);
    });

    it('should mark album card unavailable for request when already requested', () => {
      const { comp, mockSearchService } = createComponent();
      mockSearchService.getAlbum.mockReturnValue(of({
        requested: true, approved: false, available: false, fullyAvailable: false, title: 'Ten'
      }));
      comp.result = makeResult({
        type: RequestType.album, id: 'album-mbid', isArtistResult: false, requested: false,
      });

      comp.ngOnInit();

      expect(comp.result.requested).toBe(true);
      expect(comp.requestable).toBe(false);
      expect(comp.fullyLoaded).toBe(true);
    });

    it('should request album by foreignAlbumId when requesting an album card', () => {
      const { comp, mockRequestService, mockMessageService } = createComponent();
      comp.result = makeResult({ type: RequestType.album, id: 'album-mbid', isArtistResult: false, title: 'Ten' });
      const event = { preventDefault: vi.fn() };

      comp.request(event, false);

      expect(mockRequestService.requestAlbum).toHaveBeenCalledWith({ foreignAlbumId: 'album-mbid' });
      expect(comp.result.requested).toBe(true);
      expect(comp.loading).toBe(false);
    });

    it('should not request an album when request is invoked on an artist card', () => {
      const { comp, mockRequestService } = createComponent();
      comp.result = makeResult({ type: RequestType.album, id: 'artist-mbid', isArtistResult: true });
      const event = { preventDefault: vi.fn() };

      comp.request(event, false);

      expect(mockRequestService.requestAlbum).not.toHaveBeenCalled();
      expect(comp.loading).toBe(false);
    });
  });

  describe('getStatusClass', () => {
    it('should return "available" when result is available', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ available: true });
      expect(comp.getStatusClass()).toBe('available');
    });

    it('should return "approved" when result is approved but not available', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ approved: true });
      expect(comp.getStatusClass()).toBe('approved');
    });

    it('should return "denied" when result is denied', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ denied: true });
      expect(comp.getStatusClass()).toBe('denied');
    });

    it('should return "requested" when result is requested', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ requested: true });
      expect(comp.getStatusClass()).toBe('requested');
    });

    it('should return empty string when no status applies', () => {
      const { comp } = createComponent();
      comp.result = makeResult();
      expect(comp.getStatusClass()).toBe('');
    });

    it('should prioritize available over approved', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ available: true, approved: true });
      expect(comp.getStatusClass()).toBe('available');
    });
  });

  describe('getAvailabilityStatus', () => {
    it('should return Available translation when available', () => {
      const { comp, mockTranslate } = createComponent();
      comp.result = makeResult({ available: true });
      mockTranslate.instant.mockReturnValue('Available');
      expect(comp.getAvailabilityStatus()).toBe('Available');
    });

    it('should return Approved translation when approved', () => {
      const { comp, mockTranslate } = createComponent();
      comp.result = makeResult({ approved: true });
      mockTranslate.instant.mockImplementation((key: string) => {
        if (key === 'Common.Approved') return 'Approved';
        return key;
      });
      expect(comp.getAvailabilityStatus()).toBe('Approved');
    });

    it('should return empty string when no status', () => {
      const { comp } = createComponent();
      comp.result = makeResult();
      expect(comp.getAvailabilityStatus()).toBe('');
    });
  });

  describe('ngOnInit', () => {
    it('should call getExtraMovieInfo for movie type', () => {
      const { comp, mockSearchService } = createComponent();
      comp.result = makeResult({ type: RequestType.movie, imdbid: '' });
      mockSearchService.getFullMovieDetails.mockReturnValue(of({
        imdbId: 'tt999', available: true, requested: false, approved: false,
        denied: false, voteAverage: 8.0, overview: 'Updated', available4K: false,
        has4KRequest: false, denied4K: false,
      }));

      comp.ngOnInit();

      expect(comp.allow4KButton).toBe(true);
      expect(comp.requestable).toBe(true);
    });

    it('should set fullyLoaded for movie with existing imdbid', () => {
      const { comp } = createComponent();
      comp.result = makeResult({ type: RequestType.movie, imdbid: 'tt1234567' });

      comp.ngOnInit();

      expect(comp.fullyLoaded).toBe(true);
      expect(comp.requestable).toBe(true);
    });

    it('should call getExtraTvInfo for tv type', async () => {
      const { comp, mockSearchService } = createComponent();
      comp.result = makeResult({ type: RequestType.tvShow });
      mockSearchService.getTvInfoWithMovieDbId.mockResolvedValue({
        title: 'Updated Show', id: 123, requested: true,
        imdbId: 'tt999', overview: 'TV Overview', approved: false,
        fullyAvailable: false, partlyAvailable: false, denied: false,
      });

      comp.ngOnInit();
      // Wait for the async getTvInfoWithMovieDbId promise to resolve
      await vi.waitFor(() => {
        expect(comp.fullyLoaded).toBe(true);
      });
    });
  });

  describe('requestMovie (via request)', () => {
    it('should call requestService and update result on success', () => {
      const { comp, mockRequestService, mockMessageService, mockTranslate } = createComponent();
      comp.result = makeResult({ type: RequestType.movie });
      comp.isAdmin = false;
      mockRequestService.requestMovie.mockReturnValue(of({ result: true }));
      mockTranslate.instant.mockReturnValue('Request added');

      const event = { preventDefault: vi.fn() };
      comp.request(event, false);

      expect(mockRequestService.requestMovie).toHaveBeenCalled();
      expect(comp.result.requested).toBe(true);
      expect(mockMessageService.send).toHaveBeenCalledWith('Request added', 'Ok');
    });

    it('should handle request failure', () => {
      const { comp, mockRequestService, mockMessageService } = createComponent();
      comp.result = makeResult({ type: RequestType.movie });
      comp.isAdmin = false;
      mockRequestService.requestMovie.mockReturnValue(of({ result: false, errorCode: 0 }));

      const event = { preventDefault: vi.fn() };
      comp.request(event, false);

      expect(mockMessageService.sendRequestEngineResultError).toHaveBeenCalled();
    });

    it('should handle request error', () => {
      const { comp, mockRequestService, mockMessageService } = createComponent();
      comp.result = makeResult({ type: RequestType.movie });
      comp.isAdmin = false;
      mockRequestService.requestMovie.mockReturnValue(throwError(() => new Error('Network error')));

      const event = { preventDefault: vi.fn() };
      comp.request(event, false);

      expect(mockMessageService.sendRequestEngineResultError).toHaveBeenCalled();
      expect(comp.loading).toBe(false);
    });

    it('should open admin dialog for admin users', () => {
      const { comp, mockDialog } = createComponent();
      comp.result = makeResult({ type: RequestType.movie });
      comp.isAdmin = true;

      const event = { preventDefault: vi.fn() };
      comp.request(event, false);

      expect(mockDialog.open).toHaveBeenCalled();
    });

    it('should open episode request dialog for TV shows', () => {
      const { comp, mockDialog } = createComponent();
      comp.result = makeResult({ type: RequestType.tvShow });

      const event = { preventDefault: vi.fn() };
      comp.request(event, false);

      expect(mockDialog.open).toHaveBeenCalled();
    });
  });
});
