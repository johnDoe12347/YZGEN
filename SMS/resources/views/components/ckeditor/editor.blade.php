<script src="https://cdn.ckeditor.com/ckeditor5/30.0.0/classic/ckeditor.js"></script>

<div class="mb-3">
    <label for="{{ $name }}" class="form-label">Description:</label>
    <textarea name="{{ $name }}" class="form-control" id="{{ $name }}" rows="10" placeholder="Write Description here...">{!! $value ?? '' !!}</textarea>
</div>

<script>
    function DisallowNestingTables(editor) {
        editor.model.schema.addChildCheck((context, childDefinition) => {
            if (childDefinition.name === 'table' && Array.from(context.getNames()).includes('table')) {
                return false;
            }
        });
    }

    ClassicEditor.create(document.querySelector('#{{ $name }}'), {
        extraPlugins: [DisallowNestingTables],
        toolbar: ['heading', 'bold', 'italic', '|', 'link', 'insertTable', 'numberedList', 'bulletedList', '|', 'undo', 'redo'],
        table: {
            toolbar: ['tableColumn', 'tableRow', 'mergeTableCells']
        }
    }).catch(error => {
        console.error(error);
    });
</script>
