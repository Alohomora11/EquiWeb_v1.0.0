import { EquiBotHomeLogic   } from "../Logic/EquiBotHomeLogic.js"
import { RegisterLogic      } from "../../Design/Constants/Constants.js"

export default class EquiBotHome
{
    static init()
    {
        RegisterLogic(this, EquiBotHomeLogic);
    }

    #allTickers;
    #body;
    #events;

    get Body()
    {
        return this.#body ??= EquiBotHome.logic.Body(this);
    }
    get Events()
    {
        return this.#events ??= EquiBotHome.logic.Events(this);
    }
    get AllTickers()
    {
        return this.#allTickers ??= (async () => { return this.#allTickers = await EquiBotHome.logic.AllTickers(this); })();
    }

    constructor()
    {
        this.Initialize();
    }

    async Initialize()
    {
        EquiBotHome.logic.Initialize(this);
    }

    InitTickerTable(objectList)
    {
        EquiBotHome.logic.InitTickerTable(this, objectList);
    }

    BuildTable(objectList)
    {
        return EquiBotHome.logic.BuildTable(this, objectList);
    }

    Loading(bool)
    {
        return EquiBotHome.logic.Loading(this, bool);
    }
}
EquiBotHome.init();