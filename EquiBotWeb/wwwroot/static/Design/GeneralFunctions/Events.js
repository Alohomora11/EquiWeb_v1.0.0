
//***********************************************************************************************************
//Classes   :EventDelegate
//Author    :Bucky Hunt
//Abstract  :Used as parent for DOM events which provides Functionality Prior to HTML being rendered
//***********************************************************************************************************
export class EventDelegate
{
    constructor(delegate)
    {
        this.eventDelegate = delegate;
    }

    addGroup(name)
    {
        this[name] = new EventGroup(this);
    }

    addEvent(event)
    {
        if (event.constructor.name === 'Event')
        {
            this.events = {};
            event.parent = this;

            let name = event?.name ? event.name : `${event.constructor.name}${Object.keys(this.events).length}`;           
            this.events[name] = event;
            
        }
    }

    on(data)
    {
        for (var event in this.events)
        {
            !this.events[event].active && this.events[event].on(data);
        }
    }

    off()
    {
        $(this.eventDelegate).off();
    }
}

//***********************************************************************************************************
//Classes   :EventGroup
//Author    :Bucky Hunt
//Abstract  :Children of EventDelegate. Represents and Gives Functionality to Individual Events
//***********************************************************************************************************
class EventGroup
{
    #active;
    #parent;

    constructor(parent)
    {
        this.#parent = parent;
        this.#active = false;
    }

    addEvent(event)
    {
        if (event.constructor.name === 'Event')
        {
            event.parent = this.#parent;

            let name = event?.name ? event.name : `${event.constructor.name}${Object.keys(this.events).length}`;           
            this[name] = event;
            
        }
    }

    on(data)
    {
        if(!this.#active)
        {
            for (var event in this)
            {
                if(this[event].constructor.name === 'Event')
                {
                    if(!this[event].active) this[event].on(data);
                }
                
            }
            this.#active = true;
        }
        return this;
    }

    off()
    {
        if(this.#active)
        {
            for (var event in this)
            {
                if(this[event].constructor.name === 'Event')
                {
                    if(this[event].active) this[event].off();
                }
            }
            this.#active = false;
        }
        return this;
    }

    update(data)
    {
        this.off();
        this.on(data);
    }
}