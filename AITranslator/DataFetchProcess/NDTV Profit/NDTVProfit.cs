using ConsoleApp2.DataFetchProcess.NDTV_Profit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.DataFetchProcess.NDTV_Profit
{

    public class About
    {
        public string url { get; set; }
        public string text { get; set; }
    }

    public class AboveArticleHeadline
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AboveHeroImage
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AboveKeyHighlights
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class AboveLiveBlogHeadline
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AboveMarketsResearchReportsCollectionDT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AboveMarketsResearchReportsCollectionMobile
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AboveMustWatchVideoWidgetMobile
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AbovePopular
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class AboveStateOfEconomyMob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AboveTopNews
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Accesstype
    {
        public string accountId { get; set; }
        public int? integrationId { get; set; }
        public string host { get; set; }

        [JsonProperty("auth-key")]
        public string authkey { get; set; }
        public string jwtSecret { get; set; }
    }

    public class Ads
    {
        [JsonProperty("network-id")]
        public string networkid { get; set; }
        public Slots slots { get; set; }
    }

    public class AdUnit1
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit2
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit3
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit4
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit5
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit6
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit7
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AdUnit8
    {
        public string name { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
    }

    public class AffiliateTrackingpixel
    {
        public bool enabled { get; set; }
        public bool wait_to_redirect { get; set; }
    }

    public class After1cardAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class After1cardLbAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class After2cardAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class After2cardLbAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class After3cardAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class After3cardLbAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class AfterArticleMobilePara1
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AfterArticleMobilePara2
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AfterArticleMobilePara3
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AfterArticlePara1
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AfterArticlePara2
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AfterArticlePara3
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class AiSummary
    {
        public string url { get; set; }
        public string client_key { get; set; }
        public string @params { get; set; }
    }

    public class AllStories
    {
        public bool enabled { get; set; }

        [JsonProperty("section-id")]
        public int? sectionid { get; set; }

        [JsonProperty("collection-slug")]
        public string collectionslug { get; set; }
        public int? queryLimit { get; set; }
        public int? storyLimit { get; set; }
        public bool matchURLParam { get; set; }
        public string imageOptParam { get; set; }
        public List<string> excludeSections { get; set; }
        public List<string> excludeTags { get; set; }
        public bool excludePaywall { get; set; }
        public UtmParams utmParams { get; set; }
    }

    public class Alternative
    {
        public Home home { get; set; }
    }

    public class AmazonPolly
    {
        public bool enabled { get; set; }
    }

    public class AmpBudgetStripAd1
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class AmpBudgetStripAd2
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class AmpBudgetStripAd3
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class AmpBudgetStripAd4
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class AmpBudgetStripAd5
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class AmpBudgetStripAd6
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class Analytics
    {
        public string bugFender_appKey { get; set; }
        public bool enable_sendLoginData { get; set; }
        public string google_apps_web_app_url { get; set; }
    }

    public class AssociatedMetadata
    {
        public string layout { get; set; }
    }

    public class Author
    {
        public string slug { get; set; }
        public Social social { get; set; }
        public string name { get; set; }

        [JsonProperty("contributor-role")]
        public ContributorRole contributorrole { get; set; }

        [JsonProperty("avatar-url")]
        public string avatarurl { get; set; }
        public string bio { get; set; }
        public string id { get; set; }

        [JsonProperty("avatar-s3-key")]
        public string avatars3key { get; set; }

        [JsonProperty("twitter-handle")]
        public string twitterhandle { get; set; }
        public string email { get; set; }
    }

    public class AutorefreshHome
    {
        public bool enabled { get; set; }
        public int? time_interval_seconds { get; set; }
    }

    public class Axis
    {
        public string logo { get; set; }
        public string url { get; set; }
    }

    public class BankingPartner1
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BankingPartner2
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Bar
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class BelowHeader
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BelowHeaderMobile
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BelowHeadlinemob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BelowLbStoryHeadlineAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class BelowStoryHeadlineAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class BelowStoryListGridWithAd
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BelowTopNews
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BelowTopWidget
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BetweenFirstGrid
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BetweenMarketsAndExclusivesDT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BetweenMarketsAndExclusivesMob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BigFightWidget
    {
        public string script { get; set; }
        public string src { get; set; }
    }

    public class Bookmark
    {
        public bool enabled { get; set; }
    }

    public class Bookmarks
    {
        public string url { get; set; }
        public string text { get; set; }
    }

    public class BqTv
    {
        public string weekend_title { get; set; }
        public List<Schedule> schedule { get; set; }
    }

    public class BrandStudio
    {
        public string url { get; set; }
    }

    public class BreakoutAlerts
    {
        public string title { get; set; }
        public bool showBanner { get; set; }
    }

    public class BridgeKeeper
    {
        public bool enabled { get; set; }
        public int? session_count { get; set; }
    }

    public class Budget
    {
        public BudgetModuleTitle budgetModuleTitle { get; set; }

        [JsonProperty("story-budget-banner")]
        public bool storybudgetbanner { get; set; }
        public bool redirection { get; set; }
        public string redirectionURL { get; set; }
        public string pageURL { get; set; }
        public string budget_videos_collection { get; set; }
        public string budget_all_videos { get; set; }
        public bool redirect_from_home_page { get; set; }
        public bool override_switch { get; set; }
        public string pre_budget_banner { get; set; }
        public string budget_day_banner { get; set; }
        public string active_budget_page { get; set; }
        public string budget_logo { get; set; }
        public string sponsor_logo { get; set; }
        public string sponsor_logo_m { get; set; }
        public bool sponsor_band { get; set; }
        public bool budget_banner { get; set; }
        public bool activateBudgetCountdownOnly { get; set; }
        public bool activateNoCountdownNoSponsor { get; set; }
        public bool activateMarketSponsor { get; set; }
        public Sponsors sponsors { get; set; }
        public bool header_count_strip { get; set; }
        public bool budgetstrip_count_strip { get; set; }
        public string all_stories_link { get; set; }
        public string all_videos_link { get; set; }
        public DateTime budget_date { get; set; }
        public IncomeTaxCal income_tax_cal { get; set; }
        public TopBudgetModuleLink top_budget_module_link { get; set; }
        public PreBudgetModuleLink pre_budget_module_link { get; set; }

        [JsonProperty("state-of-the-economy-slug")]
        public string stateoftheeconomyslug { get; set; }
        public int? state_of_economy_slide_count { get; set; }
        public List<string> budget_reaction_slider_list { get; set; }
        public Clients clients { get; set; }
        public Feed feed { get; set; }
    }

    public class Budget2024Sponsor
    {
        public string sponsorType { get; set; }
        public string url { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public string altText { get; set; }
        public string href { get; set; }
        public bool enable { get; set; }
    }

    public class BudgetModuleTitle
    {
        public List<string> pageType { get; set; }
        public bool enable { get; set; }
    }

    public class BudgetStripAd1
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd10
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd2
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd3
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd4
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd5
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd6
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd7
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd8
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class BudgetStripAd9
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Business
    {
        public string id { get; set; }
        public int? queryLimit { get; set; }
        public int? storyLimit { get; set; }
        public bool matchURLParam { get; set; }
        public string urlParam { get; set; }
        public string imageOptParam { get; set; }
        public List<string> excludeSections { get; set; }
    }

    public class BuyCrypto
    {
        public string url { get; set; }
    }

    public class CardShare
    {
        public bool shareable { get; set; }
    }

    public class CdnImages
    {
        public string googlenews { get; set; }
    }

    public class Chartbeat
    {
        public bool enabled { get; set; }
        public string domain { get; set; }
    }

    public class Child
    {
        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public int? parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<object> children { get; set; }
        public string completeUrl { get; set; }
        public bool? isExternalLink { get; set; }
    }

    public class Clients
    {
        public List<string> blocked_list { get; set; }
        public List<string> dailyhunt { get; set; }
    }

    public class Collection
    {
        [JsonProperty("updated-at")]
        public long updatedat { get; set; }

        [JsonProperty("collection-cache-keys")]
        public List<string> collectioncachekeys { get; set; }
        public string slug { get; set; }
        public bool fallback { get; set; }
        public string name { get; set; }

        [JsonProperty("data-source")]
        public string datasource { get; set; }
        public bool automated { get; set; }
        public string template { get; set; }
        public Rules rules { get; set; }
        public string summary { get; set; }
        public string id { get; set; }

        [JsonProperty("total-count")]
        public int? totalcount { get; set; }

        [JsonProperty("collection-date")]
        public object collectiondate { get; set; }
        public List<Item> items { get; set; }

        [JsonProperty("created-at")]
        public long createdat { get; set; }
        public Metadata metadata { get; set; }
    }

    public class Config
    {
        public Ads ads { get; set; }
        public integrations integrations { get; set; }
        public Publisher publisher { get; set; }
        public Features features { get; set; }
        public Subscriptions subscriptions { get; set; }

        [JsonProperty("cdn-image")]
        public string cdnimage { get; set; }

        [JsonProperty("polltype-host")]
        public string polltypehost { get; set; }
        public Layout layout { get; set; }

        [JsonProperty("sketches-host")]
        public string sketcheshost { get; set; }
        public List<Section> sections { get; set; }
        public string env { get; set; }

        [JsonProperty("public-integrations")]
        public Publicintegrations publicintegrations { get; set; }

        [JsonProperty("image-cdn-format")]
        public string imagecdnformat { get; set; }
    }

    public class ContributorRole
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class CoverImage
    {
        public string url { get; set; }
        public bool success { get; set; }
        public Metadata metadata { get; set; }
        public string attribution { get; set; }

        [JsonProperty("extracted-data")]
        public ExtractedData extracteddata { get; set; }

        [JsonProperty("cover-image-url")]
        public string coverimageurl { get; set; }

        [JsonProperty("cover-image-s3-key")]
        public string coverimages3key { get; set; }

        [JsonProperty("cover-image-metadata")]
        public CoverImageMetadata coverimagemetadata { get; set; }
        public string caption { get; set; }
    }

    public class CoverImageMetadata
    {
        [JsonProperty("mime-type")]
        public string mimetype { get; set; }
        public int? width { get; set; }

        [JsonProperty("file-size")]
        public int? filesize { get; set; }

        [JsonProperty("file-name")]
        public string filename { get; set; }
        public int? height { get; set; }
    }

    public class Data
    {
        public Collection collection { get; set; }
        public NavigationMenu navigationMenu { get; set; }
        public string timezone { get; set; }
        public string color { get; set; }

        [JsonProperty("icon-code")]
        public string iconcode { get; set; }
        public string link { get; set; }
    }

    public class DavosLogo
    {
        public string image { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public string href { get; set; }
        public string query { get; set; }
        public string altText { get; set; }
        public Mobile mobile { get; set; }
    }

    public class DavosSponsorBand
    {
        [JsonProperty("davos-logo")]
        public DavosLogo davoslogo { get; set; }

        [JsonProperty("sponsors-logo")]
        public List<SponsorsLogo> sponsorslogo { get; set; }
    }

    public class Default
    {
        public string headline { get; set; }

        [JsonProperty("hero-image")]
        public object heroimage { get; set; }

        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public object parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<object> children { get; set; }
        public string completeUrl { get; set; }
    }

    public class DefaultImageMetadata
    {
        public int? height { get; set; }
        public int? width { get; set; }

        [JsonProperty("focus-point")]
        public List<int?> focuspoint { get; set; }
    }

    public class Desktop
    {
        public string image { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public bool enable { get; set; }
    }

    public class DfpSponsorLogos
    {
        public AdUnit1 adUnit_1 { get; set; }
        public AdUnit2 adUnit_2 { get; set; }
        public AdUnit3 adUnit_3 { get; set; }
        public AdUnit4 adUnit_4 { get; set; }
        public AdUnit5 adUnit_5 { get; set; }
        public AdUnit6 adUnit_6 { get; set; }
        public AdUnit7 adUnit_7 { get; set; }
        public AdUnit8 adUnit_8 { get; set; }
    }

    public class DisableDfp
    {
        public bool should_disable { get; set; }
    }

    public class DType
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class Election
    {
        public string parliament_img { get; set; }
        public string election_2024_img { get; set; }
        public string election_finger_img { get; set; }
        public string election_link { get; set; }
        public string election_script { get; set; }
        public string ndtv_logo { get; set; }
        public string ndtv_link { get; set; }
        public bool election_state_with_map { get; set; }
        public bool election_bigfight_with_map { get; set; }
        public Bar bar { get; set; }
        public DType d_type { get; set; }
        public IndiaMap india_map { get; set; }
        public States states { get; set; }
        public BigFightWidget big_Fight_Widget { get; set; }
        public HeavyWeights heavy_weights { get; set; }
        public ExitPoll exit_poll { get; set; }
    }

    public class EmailCampaign
    {
        public Endpoints endpoints { get; set; }
        public string banner_image_url { get; set; }
        public string watchlist_page_url { get; set; }
        public string dateFormat { get; set; }
        public string disclaimer { get; set; }
    }

    public class Endpoints
    {
        public Watchlist watchlist { get; set; }
        public WatchlistStocks watchlistStocks { get; set; }
        public Stories stories { get; set; }
        public ResearchReports researchReports { get; set; }
        public StockDetails stockDetails { get; set; }
    }

    public class EspConfig
    {
        public string base_url { get; set; }
        public string api_key { get; set; }
        public string watchlist_listname { get; set; }
        public string id1 { get; set; }
        public string id2 { get; set; }
        public string id3 { get; set; }
        public string id4 { get; set; }
        public string id5 { get; set; }
        public string id6 { get; set; }
        public string id7 { get; set; }
        public string id8 { get; set; }
        public string id9 { get; set; }
    }

    public class Exchange
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class ExitPoll
    {
        public bool enable { get; set; }
        public string src { get; set; }
        public bool state { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class ExtractedData
    {
        public string artist { get; set; }
    }

    public class Facebook
    {
        [JsonProperty("app-id")]
        public string appid { get; set; }
    }

    public class Faq
    {
        public List<Item> items { get; set; }
    }

    public class Features
    {
        public Story story { get; set; }
        public Robots robots { get; set; }
        public Login login { get; set; }
        public MostRead most_read { get; set; }
        public DisableDfp disable_dfp { get; set; }
        public Subscription subscription { get; set; }
        public MybqEditinfo mybq_editinfo { get; set; }
        public AffiliateTrackingpixel affiliate_trackingpixel { get; set; }
        public Pwa pwa { get; set; }
        public List<string> market_ticker_sections { get; set; }
        public Malibu malibu { get; set; }
        public AutorefreshHome autorefresh_home { get; set; }
        public IframeWidgetCollectionTemplate iframe_widget_collection_template { get; set; }
        public Sessions sessions { get; set; }
        public PersonalisedTab personalised_tab { get; set; }
        public RailsPages rails_pages { get; set; }
        public AmazonPolly amazon_polly { get; set; }
        public MarketTicker market_ticker { get; set; }
        public Bookmark bookmark { get; set; }
        public LoyaltyProgram loyalty_program { get; set; }
        public StockWatchlistTab stock_watchlist_tab { get; set; }
        public int? top_authors_count { get; set; }
        public int? the_latest_story_limit { get; set; }
        public Notifications notifications { get; set; }
        public MemberMenu member_menu { get; set; }
        public Budget budget { get; set; }
        public Analytics analytics { get; set; }
        public Plurals plurals { get; set; }
        public Election election { get; set; }
        public LiveTv live_tv { get; set; }
        public NdtvGlobalNav ndtv_global_nav { get; set; }
        public BreakoutAlerts breakout_alerts { get; set; }
        public HeatmapSectorAd heatmap_sector_ad { get; set; }
        public IncomeTax income_tax { get; set; }
        public IndependenceDay independence_day { get; set; }
        public List<NewsLetterList> newsLetterList { get; set; }
        public StateElections state_elections { get; set; }
        public Worldsummit worldsummit { get; set; }
        public int? liveCoverageEndExt { get; set; }
        public UsElection us_election { get; set; }
        public List<string> promo_key { get; set; }
        public bool enable_adpushup { get; set; }
        public List<string> promo_replace_key { get; set; }
        public NdtvVideoplayer ndtv_videoplayer { get; set; }
        public NdtvVideoList ndtv_video_list { get; set; }
        public string story_footer_text { get; set; }
        public SidebarMenuStaticOptions sidebar_menu_static_options { get; set; }
        public Watchlist watchlist { get; set; }
        public ResearchReportSection researchReportSection { get; set; }
        public List<SocialLink> social_links { get; set; }
        public List<string> trading_holidays { get; set; }
        public RssFeed rss_feed { get; set; }
        public SubscriptionOffer subscription_offer { get; set; }
        public List<MainMenuList> main_menu_list { get; set; }
        public GoogleBadgeContent google_badge_content { get; set; }
    }

    public class Feed
    {
        public bool enabled { get; set; }
        public LiveBlog live_blog { get; set; }
    }

    public class Feeds
    {
        [JsonProperty("all-stories")]
        public AllStories allstories { get; set; }
        public Business business { get; set; }
    }

    public class FirebaseReadConfig
    {
        public string dbInstance { get; set; }
        public string firebaseUrl { get; set; }
    }

    public class FlyingCarpetAdAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class GainerLoser
    {
        public string text { get; set; }
        public string key { get; set; }
    }

    public class GeoTag
    {
        public List<string> sources { get; set; }
        public List<string> storyTags { get; set; }
        public bool syndicationSourceCheck { get; set; }
        public bool sectionCheck { get; set; }
        public bool storyTagsCheck { get; set; }
    }

    public class GmailDiscoveryCampaign
    {
        public bool enabled { get; set; }
    }

    public class Google
    {
        [JsonProperty("app-id")]
        public string appid { get; set; }
    }

    public class GoogleBadgeContent
    {
        public bool googleBadge { get; set; }
        public string title { get; set; }
        public string subTitle { get; set; }
        public string lightBadge { get; set; }
        public string darkBadge { get; set; }
        public string profitBadge { get; set; }
        public string badgeBg { get; set; }
        public string storyPageBadge { get; set; }
        public string badgeLogo { get; set; }
        public string link { get; set; }
        public string target { get; set; }
        public string homeTitle { get; set; }
        public string homeSubTitle { get; set; }
        public string storyTitle { get; set; }
        public string storySubTitle { get; set; }
    }

    public class GoogleOauth
    {
        [JsonProperty("client-id")]
        public string clientid { get; set; }
    }

    public class GrowLogoAd
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class GutterAds1LHS
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class GutterAds1RHS
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class GutterAds2LHS
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class GutterAds2RHS
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Header
    {
        public string flag_right { get; set; }
        public string flag_left { get; set; }
    }

    public class HeatmapSectorAd
    {
        public bool show_from_dfp { get; set; }
        public DfpSponsorLogos dfp_sponsor_logos { get; set; }
    }

    public class HeavyWeights
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class HeroImageMetadata
    {
        public int? width { get; set; }
        public int? height { get; set; }

        [JsonProperty("mime-type")]
        public string mimetype { get; set; }

        [JsonProperty("file-size")]
        public int? filesize { get; set; }

        [JsonProperty("file-name")]
        public string filename { get; set; }

        [JsonProperty("focus-point")]
        public List<int?> focuspoint { get; set; }

        [JsonProperty("original-url")]
        public string originalurl { get; set; }
    }

    public class Home
    {
        public Default @default { get; set; }
    }

    public class HomepageTheme
    {
        public string src { get; set; }
        public int? height { get; set; }
        public int? width { get; set; }
    }

    public class HomepageThemeLeftMb
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
    }

    public class HomepageThemeRightMb
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
    }

    public class IframeWidgetCollectionTemplate
    {
        public bool enabled { get; set; }
    }

    public class Images
    {
        public string DesktopBanner { get; set; }
        public string MobileBanner { get; set; }
        public string DesktopBackground { get; set; }
    }

    public class IncomeTax
    {
        public string old_regime { get; set; }
        public string new_regime { get; set; }
    }

    public class IncomeTaxCal
    {
        public bool active { get; set; }
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class IndependenceDay
    {
        public bool active { get; set; }
        public Header header { get; set; }
        public SubscriptionBtn subscription_btn { get; set; }
        public PremiumSection premium_section { get; set; }
        public Paywall paywall { get; set; }
        public ReportsSection reports_section { get; set; }
        public PremiumSlider premium_slider { get; set; }
        public string subscription_background_url { get; set; }
    }

    public class IndiaMap
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class IndicesPill
    {
        public string text { get; set; }
        public string key { get; set; }
    }

    public class Instagram
    {
        public string url { get; set; }
        public string handle { get; set; }
    }

    public class integrations
    {
        public Chartbeat chartbeat { get; set; }
        public SignupCampaign signup_campaign { get; set; }
        public Moengage moengage { get; set; }

        [JsonProperty("google-oauth")]
        public GoogleOauth googleoauth { get; set; }
        public BqTv bq_tv { get; set; }

        [JsonProperty("market-api")]
        public MarketApi marketapi { get; set; }
        public Wru wru { get; set; }
        public FirebaseReadConfig firebaseReadConfig { get; set; }
        public GmailDiscoveryCampaign gmail_discovery_campaign { get; set; }
        public BridgeKeeper bridge_keeper { get; set; }
        public Utm20007 utm_20007 { get; set; }
        public EspConfig esp_config { get; set; }
        public BuyCrypto buy_crypto { get; set; }
        public Sso sso { get; set; }
        public Accesstype accesstype { get; set; }
        public Metype metype { get; set; }
        public NdtvVideo ndtvVideo { get; set; }
        public Podcast podcast { get; set; }
        public GeoTag geoTag { get; set; }
        public NdtvCmsPush ndtvCmsPush { get; set; }
        public AiSummary aiSummary { get; set; }
    }

    public class intro
    {
        public List<SlideText> slide_text { get; set; }
        public List<string> slide_images { get; set; }
    }

    public class Item
    {
        public string slug { get; set; }
        [JsonProperty("associated-metadata")]
        public AssociatedMetadata associatedmetadata { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string template { get; set; }
        public string summary { get; set; }
        public string id { get; set; }

        [JsonProperty("collection-date")]
        public object collectiondate { get; set; }
        public Metadata metadata { get; set; }
        public bool automated { get; set; }

        [JsonProperty("collection-cache-keys")]
        public List<string> collectioncachekeys { get; set; }
        public List<Item> items { get; set; }
        public object score { get; set; }
        public Item item { get; set; }
        public Story story { get; set; }
        public int? childCollectionLimit { get; set; }
        public string question { get; set; }
        public object answer { get; set; }
    }

    public class Item3
    {
        public List<string> headline { get; set; }
    }

    public class Kotak
    {
        public string logo { get; set; }
        public string url { get; set; }
    }

    public class Layout
    {
        [JsonProperty("stories-between-stacks")]
        public int? storiesbetweenstacks { get; set; }
        public List<Menu> menu { get; set; }
        public List<Stack> stacks { get; set; }

        [JsonProperty("no-of-visible-cards-in-a-blocked-story")]
        public object noofvisiblecardsinablockedstory { get; set; }
    }

    public class Lic
    {
        public string logo { get; set; }
        public string url { get; set; }
    }

    public class Link1
    {
        public string image { get; set; }
        public string url { get; set; }
    }

    public class Link2
    {
        public string type { get; set; }
        public string image { get; set; }
        public string url { get; set; }
    }

    public class Linkedin
    {
        public string url { get; set; }
        public string handle { get; set; }

        [JsonProperty("app-id")]
        public string appid { get; set; }
    }

    public class Links
    {
        public Link1 link_1 { get; set; }
        public Link2 link_2 { get; set; }
    }

    public class Live
    {
        public string text { get; set; }
        public string link { get; set; }
    }

    public class LiveBlog
    {
        public string main { get; set; }
        public string markets { get; set; }
        public string taxation { get; set; }
    }

    public class LiveBlogAfterLastParaDT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogAfterLastParaMob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogAfterOneCardDT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogAfterOneCardsMobile
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogAfterThreeCardsDT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogAfterThreeCardsMobile
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogBelowHeroImageMob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveBlogRightSidebarFilmstrip
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class LiveTv
    {
        public bool marketTicker { get; set; }
        public List<SectionName> section_name { get; set; }
        public bool sponsors { get; set; }
        public bool sponsors_list { get; set; }
    }

    public class Login
    {
        public bool enabled { get; set; }
    }

    public class LoyaltyProgram
    {
        public bool enabled { get; set; }
        public string loyalty_campaign_id { get; set; }
    }

    public class MainMenuList
    {
        public string id { get; set; }
        public string title { get; set; }
        public string completeUrl { get; set; }
        public Data data { get; set; }
    }

    public class Malibu
    {
        public bool home_page { get; set; }
        public bool single_vidible_video { get; set; }
    }

    public class MarketApi
    {
        public string endpoint { get; set; }

        [JsonProperty("client-host")]
        public string clienthost { get; set; }
        public string jwtSecret { get; set; }
    }

    public class MarketTicker
    {
        public bool enabled { get; set; }
        public List<string> order { get; set; }
    }

    public class MaxAlerts
    {
        public int? subscribed { get; set; }
        public int? non_subscribed { get; set; }
    }

    public class MaxStock
    {
        public int? subscribed { get; set; }
        public int? non_subscribed { get; set; }
    }

    public class MemberMenu
    {
        public bool watchlist_visibility { get; set; }
    }

    public class Menu
    {
        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public int? parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<Child> children { get; set; }
        public string completeUrl { get; set; }
    }

    public class Metadata
    {
        [JsonProperty("view-layout")]
        public List<ViewLayout> viewlayout { get; set; }

        [JsonProperty("vidible-playlist-id")]
        public string vidibleplaylistid { get; set; }
        public List<Section> section { get; set; }

        [JsonProperty("cover-image")]
        public CoverImage coverimage { get; set; }

        [JsonProperty("display-name")]
        public string displayname { get; set; }

        [JsonProperty("icon-code")]
        public string iconcode { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }

        [JsonProperty("file-name")]
        public string filename { get; set; }

        [JsonProperty("file-size")]
        public int? filesize { get; set; }

        [JsonProperty("mime-type")]
        public string mimetype { get; set; }

        [JsonProperty("card-share")]
        public CardShare cardshare { get; set; }

        [JsonProperty("imported-card-is-read-only")]
        public bool? importedcardisreadonly { get; set; }

        [JsonProperty("story-attributes")]
        public StoryAttributes storyattributes { get; set; }

        [JsonProperty("imported-card-id")]
        public string importedcardid { get; set; }

        [JsonProperty("sponsored-by")]
        public string sponsoredby { get; set; }

        [JsonProperty("ndtv-playlist-id")]
        public string ndtvplaylistid { get; set; }

        [JsonProperty("focus-point")]
        public List<int?> focuspoint { get; set; }

        [JsonProperty("text-to-speech")]
        public TextToSpeech texttospeech { get; set; }
    }

    public class Metype
    {
        public int? account_id { get; set; }
        public string jwtSecret { get; set; }
    }

    public class Mobile
    {
        public string image { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public bool enable { get; set; }
    }

    public class MobileMenu
    {
        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public object parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<Child> children { get; set; }
        public string completeUrl { get; set; }
    }

    public class MobileSticky
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Moengage
    {
        public bool enabled { get; set; }
        public bool newsletter { get; set; }
        public string subscribeSegment { get; set; }
        public int? debug_logs { get; set; }
        public PushNotifications pushNotifications { get; set; }

        [JsonProperty("app-id")]
        public string appid { get; set; }
    }

    public class MostRead
    {
        public List<string> allowed_tags { get; set; }
        public List<string> exclude_authors { get; set; }
    }

    public class Msn
    {
        public int? queryLimit { get; set; }
        public int? storyLimit { get; set; }
        public bool enabled { get; set; }
        public string imageOptParam { get; set; }
    }

    public class MybqEditinfo
    {
        public bool enabled { get; set; }
    }

    public class NavigationMenu
    {
        public List<object> footerLinks { get; set; }
        public List<Default> @default { get; set; }
        public List<object> verticalMenu { get; set; }
        public List<MobileMenu> mobileMenu { get; set; }
        public List<TopNavigationMenu> topNavigationMenu { get; set; }
        public List<WebTopbarMenu> WebTopbarMenu { get; set; }
        public List<WebSidebarMenu> WebSidebarMenu { get; set; }
    }

    public class NdtvCmsPush
    {
        public string url { get; set; }
        public string client_key { get; set; }
    }

    public class NdtvGlobalNav
    {
        public string url { get; set; }
    }

    public class NdtvVideo
    {
        public string url { get; set; }
        public string playlist_id { get; set; }
        public string @params { get; set; }
        public int? limit { get; set; }

        [JsonProperty("embed-player-url")]
        public string embedplayerurl { get; set; }
        public bool autoPlay { get; set; }
        public string template { get; set; }
        public List<Author> authors { get; set; }
        public string defaultSection { get; set; }
        public bool multipleSection { get; set; }
        public int? DMLastUploadedVideoID { get; set; }
    }

    public class NdtvVideoList
    {
        public bool enabled { get; set; }
    }

    public class NdtvVideoplayer
    {
        public string slug { get; set; }
        public string default_slug { get; set; }
    }

    public class NewsLetterList
    {
        public string id { get; set; }
        public string title { get; set; }
        public string subTitle { get; set; }
        public string description { get; set; }
        public string data_key { get; set; }
        public string bannerUrl { get; set; }
        public string frequency { get; set; }
        public bool enabled { get; set; }
        public Order order { get; set; }
        public Preview preview { get; set; }
    }

    public class Notifications
    {
        public bool enabled { get; set; }
        public string collection_slug { get; set; }
        public int? story_limit { get; set; }
        public int? sync_interval_time { get; set; }
        public int? max_count { get; set; }
        public int? default_count { get; set; }
    }

    public class Notify
    {
        public NotifyPush notify_push { get; set; }
        public NotifyEmail notify_email { get; set; }
    }

    public class NotifyEmail
    {
        public bool enabled { get; set; }
    }

    public class NotifyPush
    {
        public bool enabled { get; set; }
    }

    public class OneSignal
    {
        [JsonProperty("app-id")]
        public string appid { get; set; }
    }

    public class Order
    {
        public int? story { get; set; }
    }

    public class Paywall
    {
        public string reader_strip { get; set; }
        public string offer_bold_txt { get; set; }
        public string offer_txt { get; set; }
        public string bottom_strip_mb { get; set; }
        public string bottom_strip { get; set; }
    }

    public class PersonalisedTab
    {
        public bool enabled { get; set; }
        public bool bookmarks { get; set; }
        public bool stories { get; set; }
        public bool personalized_story { get; set; }
        public bool stock_stories { get; set; }
        public bool mobile_ad { get; set; }
        public bool top_author_stories { get; set; }
    }

    public class Plurals
    {
        public bool activateSponsors { get; set; }
        public bool activateAssociate { get; set; }
        public bool activateBanking { get; set; }
        public bool isAssociatePlural { get; set; }
        public bool isBankingPlural { get; set; }
        public bool isPresentingPlural { get; set; }
    }

    public class Podcast
    {
        public string HOST_API { get; set; }
        public string API_KEY { get; set; }
        public string PARTNER_ID { get; set; }
        public int? PODCAST_ID { get; set; }
        public string episode_slug { get; set; }
        public string barcode { get; set; }
        public PodcastLogo podcast_logo { get; set; }
        public HomepageTheme homepage_theme { get; set; }
        public HomepageThemeRightMb homepage_theme_right_mb { get; set; }
        public HomepageThemeLeftMb homepage_theme_left_mb { get; set; }
    }

    public class PodcastLogo
    {
        public string src { get; set; }
        public int? height { get; set; }
        public int? width { get; set; }
    }

    public class PopUpAcrossAllSectionsAndPages
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class PreBudgetModuleLink
    {
        public string home { get; set; }
        public string wadhwa { get; set; }
        public string budget { get; set; }
    }

    public class PremiumSection
    {
        public string src { get; set; }
        public string title { get; set; }
        public string offer { get; set; }
    }

    public class PremiumSlider
    {
        public string bold_title { get; set; }
        public string title { get; set; }
        public string flag_strip { get; set; }
        public string flag_strip_mb { get; set; }
        public string bold_title_mb { get; set; }
        public string flag { get; set; }
    }

    public class PresentingSponsor1
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class PresentingSponsor2
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Preview
    {
        public bool show { get; set; }
        public string imageUrl { get; set; }
    }

    public class Properties
    {
        public string isin { get; set; }
        public object aliases { get; set; }

        [JsonProperty("bse-code")]
        public object bsecode { get; set; }

        [JsonProperty("nse-code")]
        public string nsecode { get; set; }

        [JsonProperty("stock-id")]
        public int? stockid { get; set; }

        [JsonProperty("stock-exchange")]
        public StockExchange stockexchange { get; set; }

        [JsonProperty("stock-industry")]
        public StockIndustry stockindustry { get; set; }

        [JsonProperty("stock-info-provider")]
        public string stockinfoprovider { get; set; }

        [JsonProperty("updated-at")]
        public long? updatedat { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("entity-type-id")]
        public int? entitytypeid { get; set; }

        [JsonProperty("deleted-at")]
        public object deletedat { get; set; }

        [JsonProperty("created-by")]
        public int? createdby { get; set; }
        public string identifier { get; set; }

        [JsonProperty("full-name")]
        public string fullname { get; set; }

        [JsonProperty("last-updated-by")]
        public int? lastupdatedby { get; set; }

        [JsonProperty("created-at")]
        public long? createdat { get; set; }

        [JsonProperty("secondary-industry-2")]
        public SecondaryIndustry2 secondaryindustry2 { get; set; }

        [JsonProperty("secondary-industry-1")]
        public SecondaryIndustry1 secondaryindustry1 { get; set; }

        [JsonProperty("secondary-industry-3")]
        public SecondaryIndustry3 secondaryindustry3 { get; set; }
        public Exchange exchange { get; set; }
    }

    public class Publicintegrations
    {
        public Facebook facebook { get; set; }
        public Linkedin linkedin { get; set; }
        public Twitter twitter { get; set; }
        public Google google { get; set; }

        [JsonProperty("one-signal")]
        public OneSignal onesignal { get; set; }
        public Moengage moengage { get; set; }
    }

    public class Publisher
    {
        public StructureData structure_data { get; set; }
        public StorySnapshots story_snapshots { get; set; }
        public string default_image_s3_key { get; set; }
        public string environment { get; set; }
        public string cdn_image { get; set; }
        public Typeform typeform { get; set; }
        public List<Budget2024Sponsor> budget_2024_sponsors { get; set; }
        public DavosSponsorBand davos_sponsor_band { get; set; }
        public string client_app_version { get; set; }
        public string live_stream_url { get; set; }
        public bool activate_sponsor_strip { get; set; }

        [JsonProperty("story-sponsor-logo")]
        public StorySponsorLogo storysponsorlogo { get; set; }
        public bool activate_all_wap { get; set; }
        public bool activate_wap1 { get; set; }
        public bool activate_wap2 { get; set; }
        public bool activate_wap3 { get; set; }
        public bool activate_wap4 { get; set; }
        public bool activate_wap5 { get; set; }

        [JsonProperty("cdn-images")]
        public CdnImages cdnimages { get; set; }
        public bool activate_popup { get; set; }
        public bool activate_mobileBottomSticky { get; set; }
        public string client_host { get; set; }

        [JsonProperty("sponsor-impression-tag")]
        public object sponsorimpressiontag { get; set; }
        public Podcast podcast { get; set; }
        public BrandStudio brand_studio { get; set; }
        public List<string> blockedURL { get; set; }
        public bool activate_gutterAds { get; set; }
        public bool activate_afscontainer1 { get; set; }
        public bool relatedsearches1 { get; set; }
    }

    public class PushDownAboveheader
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class PushDownArticlePage
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class PushNotifications
    {
        public bool enabled { get; set; }
        public string url { get; set; }
        public string api_key { get; set; }
        public string target { get; set; }
        public string target_user { get; set; }
        public string iconUrl { get; set; }
    }

    public class Pwa
    {
        public bool cache_assets_and_route_data { get; set; }
        public bool install_popup { get; set; }
    }

    public class RailsPages
    {
        public List<string> paths { get; set; }
    }

    public class ReportsSection
    {
        public string title { get; set; }
        public string strip_img { get; set; }
        public string card_img { get; set; }
    }

    public class ResearchReports
    {
        public string url { get; set; }
        public string @params { get; set; }
        public int? sectionId { get; set; }
    }

    public class ResearchReportSection
    {
        public int? sectionId { get; set; }
        public int? count { get; set; }
    }

    public class ResRepAboveMostRead
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class ResRepBelowHeader
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class ResRepBelowMostRead
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class ResRepBtwStories1
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class ResRepBtwStories1Mob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class ResRepMrec2
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class RightSidebar
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class RightSidebarFilmstrip
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Robots
    {
        public bool block_bots { get; set; }
    }

    public class NDTVProfitModel
    {
        public string currentHostUrl { get; set; }
        public string primaryHostUrl { get; set; }
        public int? httpStatusCode { get; set; }
        public string pageType { get; set; }
        public Data data { get; set; }
        public Config config { get; set; }
        public int? appVersion { get; set; }
        public string title { get; set; }
    }

    public class RssFeed
    {
        public Feeds feeds { get; set; }
        public Msn msn { get; set; }
    }

    public class Rules
    {
    }

    public class Schedule
    {
        public string name { get; set; }
        public int? start { get; set; }
        public int? end { get; set; }
    }

    public class SecondaryIndustry1
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class SecondaryIndustry2
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class SecondaryIndustry3
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class Section
    {
        public string id { get; set; }
        public string name { get; set; }

        [JsonProperty("ancestor-ids")]
        public List<object> ancestorids { get; set; }
        public string slug { get; set; }

        [JsonProperty("collection-id")]
        public int? collectionid { get; set; }

        [JsonProperty("tree-ids")]
        public List<int?> treeids { get; set; }

        [JsonProperty("parent-id")]
        public object parentid { get; set; }
        public object data { get; set; }
    }

    public class Section2
    {
        [JsonProperty("domain-slug")]
        public object domainslug { get; set; }
        public string slug { get; set; }
        public string name { get; set; }

        [JsonProperty("section-url")]
        public string sectionurl { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public int? parentid { get; set; }

        [JsonProperty("display-name")]
        public string displayname { get; set; }
        public Collection collection { get; set; }
        public object data { get; set; }
        public string business { get; set; }
        public string markets { get; set; }
        public string technology { get; set; }

        [JsonProperty("economy-finance")]
        public string economyfinance { get; set; }
        public string nation { get; set; }
        public string trending { get; set; }

        [JsonProperty("personal-finance")]
        public string personalfinance { get; set; }
        public string sports { get; set; }
        public string auto { get; set; }

        [JsonProperty("quarterly-earnings")]
        public string quarterlyearnings { get; set; }
        public int? world { get; set; }
    }

    public class SectionName
    {
        public string name { get; set; }
        public string key { get; set; }
    }

    public class Sessions
    {
        public bool enabled { get; set; }
    }

    public class SidebarMenuStaticOptions
    {
        public Bookmarks bookmarks { get; set; }
        public Support support { get; set; }
        public About about { get; set; }
    }

    public class SignupCampaign
    {
        public bool enabled { get; set; }
        public string starts_at { get; set; }
        public string ends_at { get; set; }
        public int? free_trial_plan_id { get; set; }
    }

    public class SlideshowAd1DT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd1Mob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd2DT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd2Mob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd3DT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd3Mob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd4DT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideshowAd4Mob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SlideText
    {
        public string text { get; set; }
        public string subtext { get; set; }
    }

    public class Slots
    {
        public PopUpAcrossAllSectionsAndPages PopUpAcrossAllSectionsAndPages { get; set; }
        public GutterAds1LHS GutterAds1LHS { get; set; }
        public GutterAds2RHS GutterAds2RHS { get; set; }
        public RightSidebar RightSidebar { get; set; }
        public BelowHeader BelowHeader { get; set; }
        public AboveMarketsResearchReportsCollectionDT AboveMarketsResearchReportsCollectionDT { get; set; }
        public BetweenMarketsAndExclusivesDT BetweenMarketsAndExclusivesDT { get; set; }
        public MobileSticky MobileSticky { get; set; }
        public BetweenFirstGrid BetweenFirstGrid { get; set; }
        public AboveTopNews AboveTopNews { get; set; }
        public AboveMarketsResearchReportsCollectionMobile AboveMarketsResearchReportsCollectionMobile { get; set; }
        public AboveMustWatchVideoWidgetMobile AboveMustWatchVideoWidgetMobile { get; set; }
        public BetweenMarketsAndExclusivesMob BetweenMarketsAndExclusivesMob { get; set; }
        public PushDownAboveheader PushDownAboveheader { get; set; }
        public BelowHeaderMobile BelowHeaderMobile { get; set; }
        public BelowTopNews BelowTopNews { get; set; }
        public GrowLogoAd GrowLogoAd { get; set; }
        public SpFwBelowHeader SpFwBelowHeader { get; set; }
        public SpFwMrec1 SpFwMrec1 { get; set; }
        public SpFwAboveEditorsPick SpFwAboveEditorsPick { get; set; }
        public SpFwMrec2 SpFwMrec2 { get; set; }
        public SpFwBtwStories1 SpFwBtwStories1 { get; set; }
        public SpListingBelowHeader SpListingBelowHeader { get; set; }
        public SpListingAboveMostRead SpListingAboveMostRead { get; set; }
        public SpListingBelowMostRead SpListingBelowMostRead { get; set; }
        public SpListingBtwStories1 SpListingBtwStories1 { get; set; }
        public SpListingMrec2 SpListingMrec2 { get; set; }
        public SpListingBtwStories1Mob SpListingBtwStories1Mob { get; set; }
        public ResRepBelowHeader ResRepBelowHeader { get; set; }
        public ResRepAboveMostRead ResRepAboveMostRead { get; set; }
        public ResRepBelowMostRead ResRepBelowMostRead { get; set; }
        public ResRepBtwStories1 ResRepBtwStories1 { get; set; }
        public ResRepMrec2 ResRepMrec2 { get; set; }
        public ResRepBtwStories1Mob ResRepBtwStories1Mob { get; set; }
        public PushDownArticlePage PushDownArticlePage { get; set; }
        public AboveArticleHeadline AboveArticleHeadline { get; set; }
        public GutterAds1RHS GutterAds1RHS { get; set; }
        public GutterAds2LHS GutterAds2LHS { get; set; }
        public AbovePopular AbovePopular { get; set; }
        public RightSidebarFilmstrip RightSidebarFilmstrip { get; set; }
        public AfterArticlePara1 AfterArticlePara1 { get; set; }
        public AfterArticlePara2 AfterArticlePara2 { get; set; }
        public AfterArticlePara3 AfterArticlePara3 { get; set; }
        public StoryFooterDT StoryFooterDT { get; set; }
        public AboveHeroImage AboveHeroImage { get; set; }
        public BelowHeadlinemob BelowHeadlinemob { get; set; }
        public AfterArticleMobilePara1 AfterArticleMobilePara1 { get; set; }
        public AfterArticleMobilePara2 AfterArticleMobilePara2 { get; set; }
        public AfterArticleMobilePara3 AfterArticleMobilePara3 { get; set; }
        public StoryFooterMob StoryFooterMob { get; set; }
        public AboveLiveBlogHeadline AboveLiveBlogHeadline { get; set; }
        public AboveKeyHighlights AboveKeyHighlights { get; set; }
        public LiveBlogRightSidebarFilmstrip LiveBlogRightSidebarFilmstrip { get; set; }
        public LiveBlogAfterOneCardDT LiveBlogAfterOneCardDT { get; set; }
        public LiveBlogAfterThreeCardsDT LiveBlogAfterThreeCardsDT { get; set; }
        public LiveBlogAfterLastParaDT LiveBlogAfterLastParaDT { get; set; }
        public LiveBlogBelowHeroImageMob LiveBlogBelowHeroImageMob { get; set; }
        public LiveBlogAfterOneCardsMobile LiveBlogAfterOneCardsMobile { get; set; }
        public LiveBlogAfterThreeCardsMobile LiveBlogAfterThreeCardsMobile { get; set; }
        public LiveBlogAfterLastParaMob LiveBlogAfterLastParaMob { get; set; }
        public StocksAboveShareholding StocksAboveShareholding { get; set; }
        public StocksRightSidebar StocksRightSidebar { get; set; }
        public BelowLbStoryHeadlineAMP BelowLbStoryHeadlineAMP { get; set; }
        public After1cardLbAMP After1cardLbAMP { get; set; }
        public After2cardLbAMP After2cardLbAMP { get; set; }
        public After3cardLbAMP After3cardLbAMP { get; set; }
        public BelowStoryHeadlineAMP BelowStoryHeadlineAMP { get; set; }
        public After1cardAMP After1cardAMP { get; set; }
        public After2cardAMP After2cardAMP { get; set; }
        public After3cardAMP After3cardAMP { get; set; }
        public StickyAdAMP StickyAdAMP { get; set; }
        public FlyingCarpetAdAMP FlyingCarpetAdAMP { get; set; }
        public BelowTopWidget BelowTopWidget { get; set; }
        public SlideshowAd1DT SlideshowAd1DT { get; set; }
        public SlideshowAd2DT SlideshowAd2DT { get; set; }
        public SlideshowAd3DT SlideshowAd3DT { get; set; }
        public SlideshowAd4DT SlideshowAd4DT { get; set; }
        public BelowStoryListGridWithAd BelowStoryListGridWithAd { get; set; }
        public StoryListGridWithAdMobile StoryListGridWithAdMobile { get; set; }
        public SlideshowAd1Mob SlideshowAd1Mob { get; set; }
        public SlideshowAd2Mob SlideshowAd2Mob { get; set; }
        public SlideshowAd3Mob SlideshowAd3Mob { get; set; }
        public SlideshowAd4Mob SlideshowAd4Mob { get; set; }
        public AboveStateOfEconomyMob AboveStateOfEconomyMob { get; set; }
        public PresentingSponsor1 PresentingSponsor1 { get; set; }
        public PresentingSponsor2 PresentingSponsor2 { get; set; }
        public BankingPartner1 BankingPartner1 { get; set; }
        public BankingPartner2 BankingPartner2 { get; set; }
        public BudgetStripAd1 BudgetStripAd1 { get; set; }
        public BudgetStripAd2 BudgetStripAd2 { get; set; }
        public BudgetStripAd3 BudgetStripAd3 { get; set; }
        public BudgetStripAd4 BudgetStripAd4 { get; set; }
        public BudgetStripAd5 BudgetStripAd5 { get; set; }
        public BudgetStripAd6 BudgetStripAd6 { get; set; }
        public BudgetStripAd7 BudgetStripAd7 { get; set; }
        public BudgetStripAd8 BudgetStripAd8 { get; set; }
        public BudgetStripAd9 BudgetStripAd9 { get; set; }
        public BudgetStripAd10 BudgetStripAd10 { get; set; }
        public AmpBudgetStripAd1 AmpBudgetStripAd1 { get; set; }
        public AmpBudgetStripAd2 AmpBudgetStripAd2 { get; set; }
        public AmpBudgetStripAd3 AmpBudgetStripAd3 { get; set; }
        public AmpBudgetStripAd4 AmpBudgetStripAd4 { get; set; }
        public AmpBudgetStripAd5 AmpBudgetStripAd5 { get; set; }
        public AmpBudgetStripAd6 AmpBudgetStripAd6 { get; set; }
        public bool activateBanking { get; set; }
        public bool activateAssociate { get; set; }
        public bool activateBanking1 { get; set; }
        public string banking1url { get; set; }
        public int? banking1width { get; set; }
        public int? banking1height { get; set; }
        public string banking1altText { get; set; }
        public string banking1href { get; set; }
        public bool activateBanking2 { get; set; }
        public string banking2url { get; set; }
        public int? banking2width { get; set; }
        public int? banking2height { get; set; }
        public string banking2altText { get; set; }
        public string banking2href { get; set; }
        public bool activateBanking3 { get; set; }
        public string banking3url { get; set; }
        public int? banking3width { get; set; }
        public int? banking3height { get; set; }
        public string banking3altText { get; set; }
        public string banking3href { get; set; }
        public bool activateAssociate1 { get; set; }
        public string associate1url { get; set; }
        public int? associate1width { get; set; }
        public int? associate1height { get; set; }
        public string associate1altText { get; set; }
        public string associate1href { get; set; }
        public bool activateAssociate2 { get; set; }
        public string associate2url { get; set; }
        public int? associate2width { get; set; }
        public int? associate2height { get; set; }
        public string associate2altText { get; set; }
        public string associate2href { get; set; }
        public bool activateAssociate3 { get; set; }
        public string associate3url { get; set; }
        public int? associate3width { get; set; }
        public int? associate3height { get; set; }
        public string associate3altText { get; set; }
        public string associate3href { get; set; }
        public Wap1x11 Wap1x1_1 { get; set; }
        public Wap1x12 Wap1x1_2 { get; set; }
        public Wap1x13 Wap1x1_3 { get; set; }
        public Wap1x14 Wap1x1_4 { get; set; }
        public Wap1x15 Wap1x1_5 { get; set; }
    }

    public class Social
    {
        public Twitter twitter { get; set; }
        public Linkedin linkedin { get; set; }
        public Instagram instagram { get; set; }
    }

    public class SocialLink
    {
        public string name { get; set; }
        public string url { get; set; }
        public string icon { get; set; }
    }

    public class SpFwAboveEditorsPick
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpFwBelowHeader
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpFwBtwStories1
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SpFwMrec1
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpFwMrec2
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SpListingAboveMostRead
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpListingBelowHeader
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpListingBelowMostRead
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpListingBtwStories1
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class SpListingBtwStories1Mob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class SpListingMrec2
    {
        public string adUnit { get; set; }
        public List<int?> sizes { get; set; }
    }

    public class Sponsors
    {
        public Tata tata { get; set; }
        public Kotak kotak { get; set; }
        public Axis axis { get; set; }
        public Lic lic { get; set; }
    }

    public class SponsorsLogo
    {
        public string image { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public string href { get; set; }
        public string query { get; set; }
        public string altText { get; set; }
        public string type { get; set; }
        public Mobile mobile { get; set; }
    }

    public class Sso
    {
        public string client_id { get; set; }
        public string client_secret { get; set; }
    }

    public class Stack
    {
        [JsonProperty("show-on-locations")]
        public List<string> showonlocations { get; set; }

        [JsonProperty("background-color")]
        public string backgroundcolor { get; set; }
        public int? rank { get; set; }
        public string type { get; set; }

        [JsonProperty("story-group")]
        public string storygroup { get; set; }

        [JsonProperty("deleted-at")]
        public object deletedat { get; set; }

        [JsonProperty("max-stories")]
        public object maxstories { get; set; }
        public string id { get; set; }

        [JsonProperty("show-on-all-sections?")]
        public bool showonallsections { get; set; }
        public string heading { get; set; }
    }

    public class StateElections
    {
        public string title { get; set; }
        public string subtitle { get; set; }
        public string powered_by_text { get; set; }
        public Live live { get; set; }
        public Tracker tracker { get; set; }
        public Links links { get; set; }
    }

    public class States
    {
        public string src { get; set; }
        public string height { get; set; }
        public string width { get; set; }
        public int? disabledm { get; set; }
        public int? hp { get; set; }
    }

    public class StickyAdAMP
    {
        public int? width { get; set; }
        public int? height { get; set; }
        public string adUnit { get; set; }
        public string style_name { get; set; }
        public string deploy_environment { get; set; }
        public string section_name { get; set; }
    }

    public class StockDetails
    {
        public string url { get; set; }
    }

    public class StockExchange
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class StockIndustry
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class StocksAboveShareholding
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class StocksRightSidebar
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class StockUpdate
    {
        public string text { get; set; }
        public string key { get; set; }
    }

    public class StockWatchlistTab
    {
        public bool enabled { get; set; }
        public bool popular_stock { get; set; }
        public bool stock_stories { get; set; }
        public bool show_alarm_notification { get; set; }
        public bool push_notification_only { get; set; }
        public MaxAlerts max_alerts { get; set; }
        public MaxStock max_stock { get; set; }
    }

    public class Stories
    {
        public string url { get; set; }
        public string @params { get; set; }
    }

    public class Story
    {
        [JsonProperty("author-name")]
        public string authorname { get; set; }
        public List<Tag> tags { get; set; }
        public string headline { get; set; }
        public string slug { get; set; }

        [JsonProperty("last-published-at")]
        public object lastpublishedat { get; set; }
        public Alternative alternative { get; set; }
        public List<Section> sections { get; set; }

        [JsonProperty("access-level-value")]
        public int? accesslevelvalue { get; set; }

        [JsonProperty("hero-image-metadata")]
        public HeroImageMetadata heroimagemetadata { get; set; }

        [JsonProperty("published-at")]
        public object publishedat { get; set; }
        public string summary { get; set; }
        public string id { get; set; }

        [JsonProperty("hero-image-s3-key")]
        public string heroimages3key { get; set; }

        [JsonProperty("author-id")]
        public int? authorid { get; set; }

        [JsonProperty("first-published-at")]
        public object firstpublishedat { get; set; }

        [JsonProperty("story-template")]
        public string storytemplate { get; set; }
        public List<Author> authors { get; set; }
        public Metadata metadata { get; set; }
        public TextSelection text_selection { get; set; }
        public string default_hero_image_s3_key { get; set; }
        public DefaultImageMetadata default_image_metadata { get; set; }
        public bool enableStoriesNotAvailableRedirection { get; set; }
        public string default_hero_image_size { get; set; }
    }

    public class StoryAttributes
    {
        public List<string> syndicatedfrom { get; set; }

        [JsonProperty("syndicated-categories")]
        public List<string> syndicatedcategories { get; set; }
        public List<string> guid { get; set; }
        public List<string> reactions { get; set; }
    }

    public class StoryFooterDT
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class StoryFooterMob
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class StoryListGridWithAdMobile
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class StorySnapshots
    {
        public int? expiry_time { get; set; }
    }

    public class StorySponsorLogo
    {
        public Desktop desktop { get; set; }
        public Mobile mobile { get; set; }
    }

    public class StructureData
    {
        public string name { get; set; }
        public string publisher_name { get; set; }
        public string product_id { get; set; }
        public string logo_url { get; set; }
        public int? logo_width { get; set; }
        public int? logo_height { get; set; }
        public List<string> author_org { get; set; }
    }

    public class Subscription
    {
        public bool enabled { get; set; }
        public int? default_group_id { get; set; }
        public int? default_plan_id { get; set; }
        public List<int?> active_plans_id { get; set; }
        public List<int?> churn_user_plans_id { get; set; }
        public bool confirmation_box { get; set; }
        public string title { get; set; }
        public string sub_title { get; set; }
        public string login_url { get; set; }
        public string logout_url { get; set; }
        public string profile_url { get; set; }
        public string google_one_tap_url { get; set; }
        public string google_login { get; set; }
        public string consoleApp_endpoint { get; set; }
        public string authApp_endpoint { get; set; }
        public string subscription_btn_amount { get; set; }
        public string subscription_title { get; set; }
        public string subscription_sub_title { get; set; }
        public string subscription_sub_title_mb { get; set; }
        public string subscription_desc { get; set; }
    }

    public class SubscriptionBtn
    {
        public string shadow { get; set; }
    }

    public class SubscriptionOffer
    {
        public int? defaultActivePlanIndex { get; set; }
        public string hideFaq { get; set; }
        public List<string> offerParams { get; set; }
        public Images images { get; set; }
    }

    public class Subscriptions
    {
        public Faq faq { get; set; }
        public List<Term> terms { get; set; }
    }

    public class Support
    {
        public string url { get; set; }
        public string text { get; set; }
    }

    public class Tabs
    {
        public List<GainerLoser> gainer_loser { get; set; }
        public List<IndicesPill> indices_pills { get; set; }
        public List<StockUpdate> stock_updates { get; set; }
    }

    public class Tag
    {
        public string id { get; set; }
        public string name { get; set; }

        [JsonProperty("meta-description")]
        public object metadescription { get; set; }

        [JsonProperty("meta-title")]
        public object metatitle { get; set; }
        public string slug { get; set; }

        [JsonProperty("tag-type")]
        public string tagtype { get; set; }
        public Properties properties { get; set; }
        public string type { get; set; }

        [JsonProperty("entity-type-id")]
        public int? entitytypeid { get; set; }

        [JsonProperty("external-id")]
        public object externalid { get; set; }
    }

    public class Tata
    {
        public string logo { get; set; }
        public string url { get; set; }
    }

    public class Term
    {
        public string id { get; set; }
        public string price { get; set; }
        public string name { get; set; }
    }

    public class TextSelection
    {
        public bool enabled { get; set; }
    }

    public class TextToSpeech
    {
        [JsonProperty("is-disabled")]
        public bool isdisabled { get; set; }
    }

    public class ToastMessages
    {
        public string max_limit_reached_for_non_subscriber { get; set; }
        public string existing_stock_message { get; set; }
        public string stock_added { get; set; }
        public string stock_deleted { get; set; }
        public string watchlist_deleted { get; set; }
        public string premium_message { get; set; }
        public string error_message { get; set; }
        public string push_notification_message { get; set; }
        public string push_notification_message_subscribed { get; set; }
    }

    public class TopBudgetModuleLink
    {
        public string home { get; set; }
        public string wadhwa { get; set; }
        public string budget { get; set; }
    }

    public class TopNavigationMenu
    {
        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public object parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<object> children { get; set; }
        public string completeUrl { get; set; }
    }

    public class Tracker
    {
        public string text { get; set; }
        public string link { get; set; }
    }

    public class Twitter
    {
        public string url { get; set; }
        public string handle { get; set; }

        [JsonProperty("app-id")]
        public string appid { get; set; }
    }

    public class Typeform
    {
        public string contact_form { get; set; }
        public string student_registration_form { get; set; }
        public string team_subscription_form { get; set; }
    }

    public class UsElection
    {
        public string mapWithDetails { get; set; }
        public string mapChart { get; set; }
        public string voteCountBar { get; set; }
        public string ndtvLandingPage { get; set; }
        public string utmContext { get; set; }
    }

    public class Utm20007
    {
        public int? plan_id_trial_enabled { get; set; }
        public int? plan_id_without_trial_plan { get; set; }
    }

    public class UtmParams
    {
        public string source { get; set; }
        public string medium { get; set; }
        public string campaign { get; set; }
    }

    public class ViewLayout
    {
        public string id { get; set; }
        public string name { get; set; }
        public string key { get; set; }
    }

    public class Wap1x11
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Wap1x12
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Wap1x13
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Wap1x14
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Wap1x15
    {
        public string adUnit { get; set; }
        public List<List<int?>> sizes { get; set; }
    }

    public class Watchlist
    {
        public int? max_stocks_allowed_for_non_subscriber { get; set; }
        public int? refresh_data_interval { get; set; }
        public Notify notify { get; set; }
        public ToastMessages toast_messages { get; set; }
        //public string intro { get; set; }
        public Tabs tabs { get; set; }
        public EmailCampaign email_campaign { get; set; }
        public string url { get; set; }
    }

    public class WatchlistStocks
    {
        public string url { get; set; }
    }

    public class WebSidebarMenu
    {
        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public object parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<Child> children { get; set; }
        public string completeUrl { get; set; }
        public bool? isExternalLink { get; set; }
    }

    public class WebTopbarMenu
    {
        [JsonProperty("updated-at")]
        public object updatedat { get; set; }

        [JsonProperty("tag-name")]
        public object tagname { get; set; }

        [JsonProperty("entity-properties")]
        public object entityproperties { get; set; }

        [JsonProperty("entity-slug")]
        public object entityslug { get; set; }

        [JsonProperty("publisher-id")]
        public int? publisherid { get; set; }

        [JsonProperty("menu-group-slug")]
        public string menugroupslug { get; set; }

        [JsonProperty("item-id")]
        public int? itemid { get; set; }
        public int? rank { get; set; }
        public string title { get; set; }

        [JsonProperty("item-type")]
        public string itemtype { get; set; }

        [JsonProperty("section-slug")]
        public string sectionslug { get; set; }

        [JsonProperty("tag-slug")]
        public object tagslug { get; set; }
        public string id { get; set; }

        [JsonProperty("parent-id")]
        public object parentid { get; set; }
        public string url { get; set; }

        [JsonProperty("entity-name")]
        public object entityname { get; set; }

        [JsonProperty("created-at")]
        public object createdat { get; set; }

        [JsonProperty("section-name")]
        public string sectionname { get; set; }

        [JsonProperty("menu-group-id")]
        public int? menugroupid { get; set; }
        public Data data { get; set; }
        public List<object> children { get; set; }
        public string completeUrl { get; set; }
        public bool? isExternalLink { get; set; }
    }

    public class Worldsummit
    {
        public string name { get; set; }
        public string desk_img { get; set; }
        public string desk_height { get; set; }
        public string width { get; set; }
        public string mb_height { get; set; }
        public string link { get; set; }
        public string utm { get; set; }
    }

    public class Wru
    {
        public string host { get; set; }

        [JsonProperty("merchant-id")]
        public int? merchantid { get; set; }
        public string secret { get; set; }
    }
}
