import { CKEditor } from "@ckeditor/ckeditor5-react";
import MyEditor from "./MyEditor";

import "ckeditor5/ckeditor5.css";
import "../styles/ckeditor.css";

interface Props {
  value: string;
  onChange: (value: string) => void;
}

function DisallowNestingTables(editor: any) {
  editor.model.schema.addChildCheck(
    (context: any, childDefinition: any) => {
      if (
        childDefinition.name === "table" &&
        Array.from(context.getNames()).includes("table")
      ) {
        return false;
      }
    }
  );
}

export default function CKEditorComponent({
  value,
  onChange,
}: Props) {
  return (
    <CKEditor
      editor={MyEditor as any}
      data={value}
      config={{
        licenseKey: "GPL",

        extraPlugins: [DisallowNestingTables],

        ttoolbar: [
          "heading",
          "|",
          "bold",
          "italic",
          "|",
          "alignment",
          "|",
          "fontFamily",
          "fontSize",
          "fontColor",
          "fontBackgroundColor",
          "|",
          "insertTable",
          "|",
          "bulletedList",
          "numberedList",
          "|",
          "undo",
          "redo",
        ],

        alignment: {
          options: [
            "left",
            "center",
            "right",
            "justify",
          ],
        },

        heading: {
          options: [
            {
              model: "paragraph",
              title: "Paragraph",
              class: "ck-heading_paragraph",
            },
            {
              model: "heading1",
              view: "h1",
              title: "Heading 1",
              class: "ck-heading_heading1",
            },
            {
              model: "heading2",
              view: "h2",
              title: "Heading 2",
              class: "ck-heading_heading2",
            },
            {
              model: "heading3",
              view: "h3",
              title: "Heading 3",
              class: "ck-heading_heading3",
            },
          ],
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
      }}

      onChange={(_: any, editor: any) => {
        onChange(editor.getData());
      }}
    />
  );
}