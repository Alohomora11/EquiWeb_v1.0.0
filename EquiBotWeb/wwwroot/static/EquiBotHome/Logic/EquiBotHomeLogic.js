import { Div, Label, Button, Heading, Text, Container, Anchor, Table, TableRow, TableHeader, TableData, CheckBox, Icon, Event, Get, Put } from "../../Design/Constants/LibExports.js"

export class EquiBotHomeLogic
{
    static type = 'EquiBotHome';

    static Body ()
    {
        $('body').append(new Div({ id: 'loader' }).render);

        let div = new Div(                { class: "col-12", handle: "MainDel", style: "text-align: center; display: none;"     }).add
        (
            new Heading(        { heading: 'H1', text: 'EquiBotVirtualAnals'                                                    }),
            new Div(            { class: 'row col-12', style: 'text-align: center; padding-bottom: 25px;'                       }).add
            (
                new Label(      { text: "Where dreams are made in money!"                                                       }),
            ),
            new Div(            { class: 'col-12', style: 'padding-bottom: 25px;'                                               }).add
            (
                new Button(     { text: 'Get Results!', handle: 'NavButton'                                                     }).add
                (
                    new Event(  { name: 'GetResults', type: 'click' })
                ),
                new Button(     { text: 'Go Back!', handle: 'NavBack', style: 'display: none;'                                  }).add
                (
                    new Event(  { name: 'GoBack', type: 'click'                                                                 })
                )
            ),
            new Div(            { class: 'col-3 mx-auto entryTicker', style: 'padding-bottom: 3px;'                             }).add
            (
                new Text(       { class: 'col-12', id: 'TickerEntry'                                                            }).add
                (
                    new Event(  { name: 'FilterTable', type: 'input'                                                            }),
                    new Event(  { name: 'AddToList', type: 'change'                                                             })
                )
            ),
            new Div(            { class: 'col-3 mx-auto scrollable entryTicker', style: 'text-align: center; height: 400px;'    }).add
            (
                new Table(      { class: 'col-12', handle: 'TickerTable'                                                        }),
                new Table(      { class: 'col-12', handle: 'TickerTableAll'                                                     }),
            ),
            new Div(            { handle: 'TickerTableList', class: 'col-3 mx-auto entryTicker', style: 'text-wrap: wrap;'      }).add
            (
                new Event(      { name: 'DeleteTicker', type: 'click', selector: '.tickerLabel'                                 })
            ),
            new Div(            { handle: 'Append', class: 'col-12 row'                                                         }).add
            (
                new Event(      { name: "OpenTab", selector: ".tablinks", type: "click"                                         })
            )
        );


        $('body').append(div.render);

        return div;
    }

    static Events ()
    {
        var tickerArray = [];
        var del = this.Body.getEvents(this);

        del.EquiBotHome.FilterTable.listener  = (e) =>
        {
            var filteredList;
            e.currentTarget.value = e.currentTarget.value.toUpperCase();
            if (e.currentTarget.value === "") 
            {
                $('#TickerTableAll').show();
                $('#TickerTable').hide();
            }
            else
            {
                $('#TickerTableAll').hide();
                $('#TickerTable').show();
     
                filteredList = this.AllTickers.filter(fl => fl.ticker.startsWith(e.currentTarget.value));
                this.BuildTable(filteredList);
            }
        }

        del.EquiBotHome.AddToList.listener    = (e) =>
        {
            if (tickerArray.indexOf(e.currentTarget.value) === -1)
            {
                var tickerTableList = this.Body.findHandle('TickerTableList');

                tickerTableList.add(new Label({ text: ` <b>${e.currentTarget.value}</b>`, handle: e.target.value, class: 'tickerLabel', style: 'padding: 5px;' }).add(new Icon({ class: 'fa-solid fa-robot', style: 'color: royalblue;' })));

                tickerArray.push(e.currentTarget.value);

                e.currentTarget.value = "";

                tickerTableList.reRender();

                $('#TickerTableAll').show();
                $('#TickerTable').hide();
            }
        }

        del.EquiBotHome.DeleteTicker.listener = (e) =>
        {
            const deleteTicker = () =>
            {
                tickerArray.splice(tickerArray.indexOf(e.currentTarget.id), 1);

                var tickerTableList = this.Body.findHandle('TickerTableList');
                tickerTableList.delete(e.currentTarget.id);
                tickerTableList.reRender();
            }

            if (confirm('Are you sure you want to delete Ticker reference?')) deleteTicker();
        }

        del.EquiBotHome.GoBack.listener       = () => {
            $('.entryTicker').show();
            $('#NavButton').show();
            $('#NavBack').hide();
            $('#Append').empty().hide();
        }

        del.EquiBotHome.GetResults.listener   = async (e) =>
        {
            var getArray;

            if (tickerArray.length === 0)
            {
                return;
            }
            else
            {            
                $('.entryTicker').hide();
                $('#NavButton').hide();
                $('#NavBack').show();
                $('#Append').show();
                getArray = [];
            }
            this.Loading(true);

            try {
                tickerArray.forEach(ticker => getArray.push(EBVA.getAggs(ticker)));
                tickerArray.forEach(ticker => getArray.push(EBVA.getNews(ticker)));

                var result = await Get(getArray);

                var toCalcs = result.filter(r => r?.ticker);
                var toNews = result.filter(r => !r?.ticker);

                var calcsResult = await Put("/home/calc/aggregates", toCalcs);

                let container = new Container();

                let tab = new Div({ class: 'tabs' });
                container.add(tab);

                calcsResult?.forEach((result, index) =>
                {
                    tab.add(new Button({ class: 'tablinks', id: result.ticker, text: result.ticker, style: 'padding: 5px;' }));


                    var tabContent = new Div({ id: `${result.ticker}Tab`, class: 'tabcontent', style: 'display: none;' }).add
                    (
                        new Div({ class: 'row col-12', style: 'padding-bottom: 50px; padding-top: 50px;' }).add
                        (
                            new Heading({ heading: 'H3', text: result.ticker })
                        ),
                        new Div({ class: 'row col-12' }).add
                        (
                            new Label({ text: 'Bullish:', class: 'col-2', style: 'text-align: right;' }),
                            new Label({ text: result.bullish, class: 'col-4' }),
                            new Label({ text: 'Bearish:', class: 'col-2', style: 'text-align: right;' }),
                            new Label({ text: result.bearish, class: 'col-4' })
                        ),
                        new Div({ class: 'row col-12', style: 'padding-top: 25px; padding-bottom: 50px;' }).add
                        (
                            new Label({ text: 'CrossBullish:', class: 'col-2', style: 'text-align: right;' }),
                            new Label({ text: result.crossBullish, class: 'col-4' }),
                            new Label({ text: 'CrossBearish:', class: 'col-2', style: 'text-align: right;' }),
                            new Label({ text: result.crossBearish, class: 'col-4' })
                        ),
                        new Div({ class: 'col-12', style: 'text-align: center' }).add
                        (
                            new Label({ class: 'col-6', style: 'text-align: right; padding-right: 10px;', handle: `InsightLabelTotal${result.ticker}` }),
                            new Label({ class: 'col-6', style: 'text-align: left; padding-left: 10px;', handle: `InsightLabelNet${result.ticker}` })
                        )
                    );

                    if (index === 0)
                    {
                        tabContent.attributes.style.delete('display: none;');
                        tabContent.attributes.style.add('display: block;');
                        tabContent.attributes.class.add('active');
                    }
                    container.add(tabContent);

                    var thisNews = toNews.filter(r => r?.results?.length > 0 && r?.results?.[0]?.tickers?.includes(result.ticker));

                    let table = new Table({ style: 'border-collapse: collapse; border-spacing: 0; width: 100%;' });


                    tabContent.add(table);

                    var insightNum = 0;
                    var insightTotal = 0;

                    thisNews?.[0]?.results?.forEach(news =>
                    {
                        let insightText = "";
                        let releventInsight = news.insights.filter(n => n?.ticker?.includes(result.ticker));
                        releventInsight.forEach(insight =>
                        {
                            insightText += `${insight.sentiment}: ${insight.sentiment_reasoning}`;
                        });

                        let row = new TableRow({ style: 'width: 100%; display: block;' }).add
                        (
                            new TableData({ style: 'padding: 10px; width: 10%; ' }).add(new Anchor({ text: 'Article', href: news.article_url, target: '_blank' })),
                            new TableData({ text: news.description, style: 'padding: 10px; width: 45%;' }),
                            new TableData({ text: insightText, style: 'padding: 10px; width: 45%;' })
                        );

                        insightText.includes('positive:')
                            ? (row.children.TableData2.attributes.style.add('color: green;'), insightNum++, insightTotal++)
                            : insightText.includes('negative:')
                                ? (row.children.TableData2.attributes.style.add('color: red;'), insightNum--, insightTotal++)
                                : insightTotal++;

                        table.add(row);
                    });

                    container.findHandle(`InsightLabelTotal${result.ticker}`).attributes.text.set(`Queried: ${insightTotal}`)
                    container.findHandle(`InsightLabelNet${result.ticker}`).attributes.text.set(`Net: ${insightNum}`)

                    insightNum > 0
                        ? container.findHandle(`InsightLabelNet${result.ticker}`).attributes.style.add('color: green;')
                        : insightNum < 0
                            ? container.findHandle(`InsightLabelNet${result.ticker}`).attributes.style.add('color: red;')
                            : null;

                });

                this.Body.findHandle('Append').delete().add(container).reRender();

            }
            catch(err)
            {
                console.error('GetResults error', err);
                alert('Error fetching results. See console for details.');
            }
            finally
            {
                this.Loading(false);
            }
        }

        del.EquiBotHome.OpenTab.listener      = (e) => {
            $('.tabcontent').attr('style', 'display: none;').removeClass('active');
            $(`#${e.currentTarget.id}Tab`).attr('style', 'display: block;').addClass('active');
        };

        del.EquiBotHome.on();

        return del;
    }

    static async AllTickers ()
    {
        var allTickers = [];
        // kept for backward-compat; redirect to FetchAllTickers
        return await EquiBotHomeLogic.FetchAllTickers();
    }

    static async FetchAllTickers ()
    {
        var allTickers = [];
        try {
            var result = await Get(EBVA.GetAllTickers());
            if (Array.isArray(result)) {
                result.forEach(x => {
                    try {
                        if (x && Array.isArray(x.results)) {
                            allTickers.push(...x.results);
                        }
                    } catch(e) { console.warn('Skipping invalid ticker response', e); }
                });
            }
        } catch(err) {
            console.error('FetchAllTickers error', err);
        }
        return allTickers;
    }

    static async Initialize ()
    {
        // 'this' is the host instance when called via RegisterLogic wrapper
        const host = this;
        try {
            host.Loading(true);
            // ensure body is rendered
            host.Body;

            // fetch all tickers via the host getter which will populate internal cache
            const all = await host.AllTickers;

            // initialize ticker table with fetched list
            host.InitTickerTable(all || []);

            // ensure events wired
            host.Events;
        }
        catch(err)
        {
            console.error('Initialize error', err);
        }
        finally
        {
            try { host.Loading(false); } catch(e){ console.warn('host loading hide failed', e); }
        }
    }

    static InitTickerTable (objectList)
    {
        var tickerTableAll = this.Body.findHandle('TickerTableAll');

        objectList.forEach(t =>
        {
            tickerTableAll.add
            (
                new TableRow().add
                (
                    new TableData({ text: t.ticker })
                )
            );
        });

        tickerTableAll.reRender();
    }

    static BuildTable (objectList)
    {
        var tickerTable = this.Body.findHandle('TickerTable');
        tickerTable.delete();

        objectList.forEach(t => {
            tickerTable.add
            (
                new TableRow().add
                (
                    new TableData({ text: t.ticker })
                )
            );
        });

        tickerTable.reRender();
    }

    static Loading (bool)
    {
        if (bool === true)
        {
            $('#loader').show();
            $('#MainDel').hide();
        }
        else if (bool === false)
        {
            $('#loader').hide();
            $('#MainDel').show();
        }
    }
}