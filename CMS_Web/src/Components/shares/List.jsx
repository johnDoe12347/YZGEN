import React from "react";
import MarkIcon from "./MarkIcon";

const List = ({ listData, iconClassName }) => {
  return (
    <>
      <div>
        {listData.map((list, i) => {
          return (
            <div className="flex gap-3 space-y-6">
              <div>
                <MarkIcon className={iconClassName} />
              </div>
              <p>{list}</p>
            </div>
          );
        })}
      </div>
    </>
  );
};

export default List;
