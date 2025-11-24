import { AttributeLogic } from "../../Logic/AttributeLogic.js"
import { ValueAttribute } from "../Abstract/ValueAttribute.js"
import { ListAttribute  } from "../Abstract/ListAttribute.js"
import { RegisterLogic  } from "../../Constants/Constants.js"

//***********************************************************************************************************
//Class     :Attributes
//Author    :Bucky Hunt
//Abstract  :Class that all HTML elements inherit properties from
//***********************************************************************************************************
export class Attributes
{
    static init()
    {
        RegisterLogic(this, AttributeLogic);
    }

    #options;
    #renderTag;
    #renderText;
    #properties =
    {
        class:          undefined,
        style:          undefined,
        id:             undefined,
        text:           undefined,
        value:          undefined,
        title:          undefined,
        attr:           undefined,
        href:           undefined,
        target:         undefined,
        data:           undefined,
        dataDismiss:    undefined,
        heading:        undefined,
        src:            undefined,
        alt:            undefined,
        placeholder:    undefined,
        maxLength:      undefined,
        rows:           undefined,
        rowSpan:        undefined,
        colSpan:        undefined,
        name:           undefined,
        min:            undefined,
        step:           undefined,
        checked:        undefined,
        disabled:       undefined,
        selected:       undefined,
    }

    get class()
    {
        return this.#properties.class       ??= new ListAttribute(this, this.#options.class, (value) => ` class="${value}"`);
    }
    get style()
    {
        return this.#properties.style       ??= new ListAttribute(this, this.#options.style, (value) => ` style="${value}"`);
    }
    get id()
    {
        return this.#properties.id          ??= new ValueAttribute(this, this.#options.id, (value) => ` id="${value}"`);
    }
    get text()
    {
        return this.#properties.text        ??= new ValueAttribute(this, this.#options.text, (value) => `${value}`, true);
    }
    get value()
    {
        return this.#properties.value       ??= new ValueAttribute(this, this.#options.value, (value) => ` value="${value}"`);
    }
    get title()
    {
        return this.#properties.title       ??= new ValueAttribute(this, this.#options.title, (value) => ` title="${value}"`);
    }
    get attr()
    {
        return this.#properties.attr        ??= new ValueAttribute(this, this.#options.attr, (value) => ` ${value}`);
    }
    get href()
    {
        return this.#properties.href        ??= new ValueAttribute(this, this.#options.href, (value) => ` href="${value}"`);
    }
    get target()
    {
        return this.#properties.target      ??= new ValueAttribute(this, this.#options.target, (value) => ` target="${value}"`);
    }
    get data()
    {
        return this.#properties.data        ??= new ValueAttribute(this, this.#options.data, (value) => ` data="${value}"`);
    }
    get dataDismiss()
    {
        return this.#properties.dataDismiss ??= new ValueAttribute(this, this.#options.dataDismiss, (value) => ` data-dismiss="${value}"`);
    }
    get heading()
    {
        return this.#properties.heading     ??= new ValueAttribute(this, this.#options.heading, (value) => `${value}`);
    }
    get src()
    {
        return this.#properties.src         ??= new ValueAttribute(this, this.#options.src, (value) => ` src="${value}"`);
    }
    get alt()
    {
        return this.#properties.alt         ??= new ValueAttribute(this, this.#options.alt, (value) => ` alt="${value}"`);
    }
    get placeholder()
    {
        return this.#properties.placeholder ??= new ValueAttribute(this, this.#options.placeholder, (value) => ` placeholder="${value}"`);
    }
    get maxLength()
    {
        return this.#properties.maxLength   ??= new ValueAttribute(this, this.#options.maxLength, (value) => ` maxLength="${value}"`);
    }
    get rows()
    {
        return this.#properties.rows        ??= new ValueAttribute(this, this.#options.rows, (value) => ` rows="${value}"`);
    }
    get rowSpan()
    {
        return this.#properties.rowSpan     ??= new ValueAttribute(this, this.#options.rowSpan, (value) => ` rowspan="${value}"`);
    }
    get colSpan()
    {
        return this.#properties.colSpan     ??= new ValueAttribute(this, this.#options.colSpan, (value) => ` colspan="${value}"`);
    }
    get name()
    {
        return this.#properties.name        ??= this.#properties.name = new ValueAttribute(this, this.#options.name, (value) => ` name="${value}"`);
    }
    get min()
    {
        return this.#properties.min         ??= new ValueAttribute(this, this.#options.min, (value) => ` min="${value}"`);
    }
    get step()
    {
        return this.#properties.step        ??= new ValueAttribute(this, this.#options.step, (value) => ` step="${value}"`);
    }
    get checked()
    {
        return this.#properties.checked     ??= new ValueAttribute(this, this.#options.checked, (value) => value ? ' checked' : "");
    }
    get disabled()
    {
        return this.#properties.disabled    ??= new ValueAttribute(this, this.#options.disabled, (value) => value ? ' disabled' : "");
    }
    get selected()
    {
        return this.#properties.selected    ??= new ValueAttribute(this, this.#options.id, (value) => value ? ' selected' : "");
    }
    get renderTag()
    {
        return this.#renderTag ??= Attributes.logic.renderTag(this, this.#properties);
    }
    get renderText()
    {
        return this.#renderText ??= Attributes.logic.renderText(this, this.#properties.text);
    }

    //====================================================================================================================
    //Method    :Constructor
    //Author    :Bucky Hunt
    //Abstract  :Constructor for the class
    //====================================================================================================================
    constructor(options)
    {
        this.#options = options;

        for (var prop in this.#options)
        {
            if (prop in this) this[prop];
        }
    }

    //====================================================================================================================
    //Method    :resetTag
    //Author    :Bucky Hunt
    //Abstract  :sets field to render updated tag
    //====================================================================================================================
    resetTag()
    {
        this.#renderTag = undefined;
    }

    //====================================================================================================================
    //Method    :resetText
    //Author    :Bucky Hunt
    //Abstract  :sets field to render updated text
    //====================================================================================================================
    resetText()
    {
        this.#renderText = undefined;
    }

    //====================================================================================================================
    //Method    :delete
    //Author    :Bucky Hunt
    //Abstract  :deletes child attribute of tag by reference
    //====================================================================================================================
    delete(arg)
    {
        return Attributes.logic.delete(this, this.#properties, arg);
    }
}
Attributes.init()



