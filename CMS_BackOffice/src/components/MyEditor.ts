import {
  ClassicEditor,
  Essentials,
  Paragraph,
  Heading,
  Bold,
  Italic,
  Link,
  List,
  ListProperties,
  Table,
  TableToolbar,
  TableProperties,
  TableCellProperties,
  FontFamily,
  FontSize,
  FontColor,
  FontBackgroundColor,
  Alignment,
} from "ckeditor5";

class MyEditor extends ClassicEditor { }

(MyEditor as any).builtinPlugins = [
  Essentials,
  Paragraph,
  Heading,
  Bold,
  Italic,
  Link,
  List,
  ListProperties,
  Table,
  TableToolbar,
  TableProperties,
  TableCellProperties,
  FontFamily,
  FontSize,
  FontColor,
  FontBackgroundColor,
  Alignment,
];

(MyEditor as any).defaultConfig = {
  licenseKey: "GPL",

  toolbar: {
    items: [
      "heading",
      "|",
      "bold",
      "italic",
      "fontFamily",
      "fontSize",
      "fontColor",
      "fontBackgroundColor",
      "|",
      "alignment",
      "|",
      "bulletedList",
      "numberedList",
      "|",
      "insertTable",
      "|",
      "undo",
      "redo",
    ],
  },

  heading: {
    options: [
      { model: "paragraph", title: "Paragraph" },
      { model: "heading1", view: "h1", title: "Heading 1" },
      { model: "heading2", view: "h2", title: "Heading 2" },
      { model: "heading3", view: "h3", title: "Heading 3" },
    ],
  },

  // 👇 Put them here
  fontSize: {
    options: [
      10,
      12,
      14,
      "default",
      18,
      20,
      24,
      30,
      36,
    ],
  },

  fontFamily: {
    supportAllValues: true,
  },

  fontColor: {
    columns: 5,
  },

  fontBackgroundColor: {
    columns: 5,
  },

  list: {
    properties: {
      styles: true,
    },
  },

  table: {
    contentToolbar: [
      "tableColumn",
      "tableRow",
      "mergeTableCells",
    ],
  },
  alignment: {
    options: [
      "left",
      "center",
      "right",
      "justify",
    ],
  },
};
export default MyEditor;